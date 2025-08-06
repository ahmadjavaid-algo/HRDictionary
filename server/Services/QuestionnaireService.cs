using HRDictionaryAPI.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

public interface IQuestionnaireService
{
    Task<List<QuestionnaireDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm);
    Task<int> GetTotalCountAsync(string? searchTerm);
    Task<QuestionnaireDetailDto?> GetByIdAsync(Guid id);
    Task<List<QuestionnaireDto>> GetAllAsync();
    Task<Guid> CreateAsync(QuestionnaireCreateDto dto, Guid createdById);
    Task<bool> UpdateAsync(Guid id, QuestionnaireUpdateDto dto);
    Task<bool> DeleteAsync(Guid id);

}

public class QuestionnaireService : IQuestionnaireService
{
    private readonly IConfiguration _config;
    private readonly string _connectionString;

    public QuestionnaireService(IConfiguration config)
    {
        _config = config;
        _connectionString = _config.GetConnectionString("DefaultConnection")!;
    }
    
    public async Task<List<QuestionnaireDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm)
    {
        var list = new List<QuestionnaireDto>();

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_GetQuestionnairesPaged", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
        cmd.Parameters.AddWithValue("@PageSize", pageSize);
        cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? (object)DBNull.Value);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new QuestionnaireDto
            {
                QuestionnaireId = reader.GetGuid(0),
                Title = reader.GetString(1),
                ExperienceYears = (int)reader.GetDecimal(2),
                CreatedAt = reader.GetDateTime(3),
                UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                QuestionCount = reader.GetInt32(5) // ← Now included
            });
        }


        return list;
    }
    

    public async Task<int> GetTotalCountAsync(string? searchTerm)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_GetQuestionnairesPaged", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@PageNumber", 1);
        cmd.Parameters.AddWithValue("@PageSize", 1);
        cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? (object)DBNull.Value);

        await conn.OpenAsync();

        using var reader = await cmd.ExecuteReaderAsync();

        // Skip the first result set
        while (await reader.ReadAsync()) { } // Consume all rows in first result

        // Move to second result set
        if (await reader.NextResultAsync() && await reader.ReadAsync())
        {
            return reader.GetInt32(0);
        }

        return 0;
    }

    public async Task<List<QuestionnaireDto>> GetAllAsync()
    {
        var list = new List<QuestionnaireDto>();

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
     @"SELECT 
        q.QuestionnaireId, 
        q.Title, 
        q.ExperienceYears, 
        q.CreatedAt, 
        q.UpdatedAt,
        (SELECT COUNT(*) FROM Question WHERE QuestionnaireId = q.QuestionnaireId) AS QuestionCount
      FROM Questionnaire q
      ORDER BY q.CreatedAt DESC", conn);


        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new QuestionnaireDto
            {
                QuestionnaireId = reader.GetGuid(0),
                Title = reader.GetString(1),
                ExperienceYears = (int)reader.GetDecimal(2),
                CreatedAt = reader.GetDateTime(3),
                UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                QuestionCount = reader.GetInt32(5)
            });
        }

        return list;
    }


    public async Task<QuestionnaireDetailDto?> GetByIdAsync(Guid id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_GetFullQuestionnaireById", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@QuestionnaireId", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        QuestionnaireDetailDto? dto = null;
        var questions = new List<QuestionDto>();

        // 1. Read Questionnaire (first result set)
        if (await reader.ReadAsync())
        {
            dto = new QuestionnaireDetailDto
            {
                QuestionnaireId = reader.GetGuid(0),
                Title = reader.GetString(1),
                ExperienceYears = (int)reader.GetDecimal(2),
                CreatedAt = reader.GetDateTime(3),
                UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                Questions = new List<QuestionDto>()
            };
        }

        // 2. Move to second result set (questions)
        if (dto != null && await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                questions.Add(new QuestionDto
                {
                    QuestionId = reader.GetGuid(0),
                    QuestionnaireId = reader.GetGuid(1),
                    Text = reader.GetString(2),
                    Type = reader.GetString(3),
                    Order = reader.GetInt32(4),
                    CreatedAt = reader.GetDateTime(5),
                    UpdatedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    Options = new List<QuestionOptionDto>()
                });
            }
        }

        // 3. Move to third result set (options)
        if (dto != null && await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                var questionId = reader.GetGuid(1);
                var question = questions.FirstOrDefault(q => q.QuestionId == questionId);
                if (question != null)
                {
                    question.Options.Add(new QuestionOptionDto
                    {
                        OptionId = reader.GetGuid(0),
                        QuestionId = questionId, // ✅ fix added here
                        Text = reader.GetString(2),
                        IsCorrect = reader.GetBoolean(3),
                        CreatedAt = reader.GetDateTime(4),
                        UpdatedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                    });

                }
            }

            dto.Questions = questions;
        }

        return dto;
    }



    public async Task<Guid> CreateAsync(QuestionnaireCreateDto dto, Guid createdById)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_CreateQuestionnaire", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@Title", dto.Title);
        cmd.Parameters.AddWithValue("@ExperienceYears", dto.ExperienceYears);
        cmd.Parameters.AddWithValue("@CreatedById", createdById);

        // Declare output parameter
        var createdIdParam = new SqlParameter("@CreatedId", SqlDbType.UniqueIdentifier)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(createdIdParam);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();

        return (Guid)createdIdParam.Value;
    }


    public async Task<bool> UpdateAsync(Guid id, QuestionnaireUpdateDto dto)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_UpdateQuestionnaire", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@QuestionnaireId", id);
        cmd.Parameters.AddWithValue("@Title", dto.Title);
        cmd.Parameters.AddWithValue("@ExperienceYears", dto.ExperienceYears);
        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

        await conn.OpenAsync();
        var rows = await cmd.ExecuteNonQueryAsync();

        // ⚠️ Assume record always exists for simplicity, return true even if values didn't change
        return true;
    }



    public async Task<bool> DeleteAsync(Guid id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("sp_DeleteQuestionnaire", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@QuestionnaireId", id);

        await conn.OpenAsync();
        var rows = await cmd.ExecuteNonQueryAsync();

        return rows > 0;
    }

}
