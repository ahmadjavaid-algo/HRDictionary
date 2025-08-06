using System.Data;
using System.Data.SqlClient;
using Dapper;
using HRDictionaryAPI.DTOs;
using Microsoft.Extensions.Configuration;

namespace HRDictionaryAPI.Services
{
    public class QuestionOptionService : IQuestionOptionService
    {
        private readonly IConfiguration _config;

        public QuestionOptionService(IConfiguration config)
        {
            _config = config;
        }

        private IDbConnection CreateConnection() =>
            new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<Guid> AddOptionAsync(Guid questionId, QuestionOptionCreateRequest dto)
        {
            using var connection = CreateConnection();
            var newId = Guid.NewGuid();

            var parameters = new DynamicParameters();
            parameters.Add("@OptionId", newId); // Input only
            parameters.Add("@QuestionId", questionId);
            parameters.Add("@Text", dto.Text);
            parameters.Add("@IsCorrect", dto.IsCorrect);

            await connection.ExecuteAsync("sp_AddQuestionOption", parameters, commandType: CommandType.StoredProcedure);
            return newId;
        }

        public async Task<QuestionOptionDto?> GetByIdAsync(Guid id)
        {
            using var connection = CreateConnection();

            var sql = @"SELECT OptionId, QuestionId, Text, IsCorrect, CreatedAt, UpdatedAt
                FROM QuestionOption
                WHERE OptionId = @Id";

            return await connection.QueryFirstOrDefaultAsync<QuestionOptionDto>(
                sql,
                new { Id = id }
            );
        }


        public async Task UpdateOptionAsync(Guid OptionId, QuestionOptionUpdateRequest dto)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@OptionId",OptionId);
            parameters.Add("@Text", dto.Text);
            parameters.Add("@IsCorrect", dto.IsCorrect);
            parameters.Add("@UpdatedAt", DateTime.UtcNow);

            await connection.ExecuteAsync("sp_UpdateQuestionOption", parameters, commandType: CommandType.StoredProcedure);
        }


        public async Task DeleteOptionAsync(Guid optionId)
        {
            using var connection = CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@OptionId", optionId);

            await connection.ExecuteAsync("sp_DeleteQuestionOption", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
