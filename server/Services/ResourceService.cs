using System.Data;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using HRDictionaryAPI.DTOs;
using Microsoft.Extensions.Configuration;

namespace HRDictionaryAPI.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IConfiguration _config;

        public ResourceService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<PagedResponseDto<ResourceListDto>> GetAllResourcesWithPaginationAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var resources = new Dictionary<Guid, ResourceListDto>();
            int totalCount = 0;

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetResourcesWithTech", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);
            cmd.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? DBNull.Value : searchTerm);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var resourceId = reader.GetGuid(reader.GetOrdinal("ResourceId"));
                if (!resources.ContainsKey(resourceId))
                {
                    resources[resourceId] = new ResourceListDto
                    {
                        Id = resourceId,
                        FullName = reader.GetString(reader.GetOrdinal("FullName")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        Age = reader.GetInt32(reader.GetOrdinal("Age")),
                        ExperienceYears = reader.GetDecimal(reader.GetOrdinal("ExperienceYears")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        ResumePath = reader.IsDBNull(reader.GetOrdinal("ResumePath")) ? null : reader.GetString(reader.GetOrdinal("ResumePath")),
                        InterviewCount = reader.IsDBNull(reader.GetOrdinal("InterviewCount")) ? 0 : reader.GetInt32(reader.GetOrdinal("InterviewCount")),
                        TechnologyStacks = new List<TechnologyDto>()
                    };
                }

                if (!reader.IsDBNull(reader.GetOrdinal("TechId")))
                {
                    resources[resourceId].TechnologyStacks.Add(new TechnologyDto
                    {
                        TechId = reader.GetGuid(reader.GetOrdinal("TechId")),
                        Name = reader.GetString(reader.GetOrdinal("TechName")),
                        Type = reader.GetString(reader.GetOrdinal("Type"))
                    });
                }
            }
            // Read Questionnaire IDs for each resource
            var resourceIds = resources.Keys.ToList();
            if (resourceIds.Any())
            {
                var idList = string.Join(",", resourceIds.Select(id => $"'{id}'"));
                var questionnaireQuery = $@"
        SELECT ResourceId, QuestionnaireId
        FROM ResourceQuestionnaire
        WHERE ResourceId IN ({idList})";

                using var qCmd = new SqlCommand(questionnaireQuery, conn);
                using var qReader = await qCmd.ExecuteReaderAsync();

                while (await qReader.ReadAsync())
                {
                    var resId = qReader.GetGuid(0);
                    var qId = qReader.GetGuid(1);
                    if (resources.TryGetValue(resId, out var res))
                    {
                        res.QuestionnaireIds.Add(qId);
                    }
                }
            }


            if (await reader.NextResultAsync() && await reader.ReadAsync())
            {
                totalCount = reader.GetInt32(0);
            }

            return new PagedResponseDto<ResourceListDto>
            {
                Items = resources.Values.ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        public async Task<List<QuestionnaireDto>> GetAssignedQuestionnairesAsync(Guid resourceId)
        {
            var list = new List<QuestionnaireDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand(@"
        SELECT q.QuestionnaireId, q.Title, q.ExperienceYears, q.CreatedAt, q.UpdatedAt,
               (SELECT COUNT(*) FROM Question WHERE QuestionnaireId = q.QuestionnaireId) AS QuestionCount
        FROM ResourceQuestionnaire rq
        INNER JOIN Questionnaire q ON q.QuestionnaireId = rq.QuestionnaireId
        WHERE rq.ResourceId = @ResourceId
        ORDER BY q.CreatedAt DESC", conn);

            cmd.Parameters.AddWithValue("@ResourceId", resourceId);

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



        public async Task<Guid> CreateResourceAsync(ResourceCreateRequest request, Guid userId, string userName)
        {
            var resourceId = Guid.NewGuid();
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            // 🚨 Check for existing email
            using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Resource WHERE Email = @Email", conn))
            {
                checkCmd.Parameters.AddWithValue("@Email", request.Email);
                var count = (int)await checkCmd.ExecuteScalarAsync();
                if (count > 0)
                    throw new Exception($"Email '{request.Email}' is already taken.");
            }

            using (var cmd = new SqlCommand("sp_InsertResource", conn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@ResourceId", resourceId);
                cmd.Parameters.AddWithValue("@FullName", request.FullName);
                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@Age", request.Age);
                cmd.Parameters.AddWithValue("@ExperienceYears", request.ExperienceYears);
                cmd.Parameters.AddWithValue("@IsActive", true);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@ResumePath", string.IsNullOrWhiteSpace(request.ResumePath) ? DBNull.Value : request.ResumePath);

                await cmd.ExecuteNonQueryAsync();
            }

            foreach (var tech in request.Technologies)
            {
                if (string.IsNullOrWhiteSpace(tech.Type) || tech.TechId == Guid.Empty)
                    continue;

                using var techCmd = new SqlCommand("INSERT INTO ResourceTechnology (ResourceId, TechId, Type) VALUES (@ResourceId, @TechId, @Type)", conn);
                techCmd.Parameters.AddWithValue("@ResourceId", resourceId);
                techCmd.Parameters.AddWithValue("@TechId", tech.TechId);
                techCmd.Parameters.AddWithValue("@Type", tech.Type);
                await techCmd.ExecuteNonQueryAsync();
            }
            // Insert ResourceQuestionnaire entries
            foreach (var qId in request.QuestionnaireIds.Distinct())
            {
                using var qCmd = new SqlCommand("INSERT INTO ResourceQuestionnaire (ResourceId, QuestionnaireId) VALUES (@ResourceId, @QuestionnaireId)", conn);
                qCmd.Parameters.AddWithValue("@ResourceId", resourceId);
                qCmd.Parameters.AddWithValue("@QuestionnaireId", qId);
                await qCmd.ExecuteNonQueryAsync();
            }


            await LogResourceAudit(conn, resourceId, "Create", userId, userName, request);
            return resourceId;
        }

        public async Task<bool> UpdateResourceAsync(Guid id, ResourceUpdateRequest request, Guid userId, string userName)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            // 🚨 Check for email duplication (excluding the current resource)
            using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Resource WHERE Email = @Email AND ResourceId != @ResourceId", conn))
            {
                checkCmd.Parameters.AddWithValue("@Email", request.Email);
                checkCmd.Parameters.AddWithValue("@ResourceId", id);
                var count = (int)await checkCmd.ExecuteScalarAsync();
                if (count > 0)
                    throw new Exception($"Email '{request.Email}' is already used by another resource.");
            }

            using (var cmd = new SqlCommand("sp_UpdateResource", conn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@ResourceId", id);
                cmd.Parameters.AddWithValue("@FullName", request.FullName);
                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@Age", request.Age);
                cmd.Parameters.AddWithValue("@ExperienceYears", request.ExperienceYears);
                cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@ResumePath", string.IsNullOrWhiteSpace(request.ResumePath) ? DBNull.Value : request.ResumePath);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                if (rowsAffected == 0) return false;
            }

            using (var delCmd = new SqlCommand("DELETE FROM ResourceTechnology WHERE ResourceId = @ResourceId", conn))
            {
                delCmd.Parameters.AddWithValue("@ResourceId", id);
                await delCmd.ExecuteNonQueryAsync();
            }
            // Delete existing questionnaire associations
            using (var delQCmd = new SqlCommand("DELETE FROM ResourceQuestionnaire WHERE ResourceId = @ResourceId", conn))
            {
                delQCmd.Parameters.AddWithValue("@ResourceId", id);
                await delQCmd.ExecuteNonQueryAsync();
            }

            // Re-insert new questionnaire associations
            foreach (var qId in request.QuestionnaireIds.Distinct())
            {
                using var qCmd = new SqlCommand("INSERT INTO ResourceQuestionnaire (ResourceId, QuestionnaireId) VALUES (@ResourceId, @QuestionnaireId)", conn);
                qCmd.Parameters.AddWithValue("@ResourceId", id);
                qCmd.Parameters.AddWithValue("@QuestionnaireId", qId);
                await qCmd.ExecuteNonQueryAsync();
            }


            foreach (var tech in request.Technologies)
            {
                if (string.IsNullOrWhiteSpace(tech.Type) || tech.TechId == Guid.Empty)
                    continue;

                using var techCmd = new SqlCommand("INSERT INTO ResourceTechnology (ResourceId, TechId, Type) VALUES (@ResourceId, @TechId, @Type)", conn);
                techCmd.Parameters.AddWithValue("@ResourceId", id);
                techCmd.Parameters.AddWithValue("@TechId", tech.TechId);
                techCmd.Parameters.AddWithValue("@Type", tech.Type);
                await techCmd.ExecuteNonQueryAsync();
            }

            await LogResourceAudit(conn, id, "Update", userId, userName, request);
            return true;
        }



        public async Task SoftDeleteResourceAsync(Guid id, Guid userId, string userName)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using (var cmd = new SqlCommand("sp_SoftDeleteResource", conn) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@ResourceId", id);
                await cmd.ExecuteNonQueryAsync();
            }

            var snapshot = JsonSerializer.Serialize(new { SoftDeleted = true });

            using var logCmd = new SqlCommand("sp_InsertResourceAuditLog", conn) { CommandType = CommandType.StoredProcedure };
            logCmd.Parameters.AddWithValue("@ResourceId", id);
            logCmd.Parameters.AddWithValue("@Action", "SoftDelete");
            logCmd.Parameters.AddWithValue("@PerformedById", userId);
            logCmd.Parameters.AddWithValue("@PerformedByName", userName);
            logCmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
            logCmd.Parameters.AddWithValue("@Snapshot", snapshot);
            await logCmd.ExecuteNonQueryAsync();
        }

        private async Task LogResourceAudit(SqlConnection conn, Guid resourceId, string action, Guid userId, string userName, object snapshotObj)
        {
            var snapshot = JsonSerializer.Serialize(snapshotObj);

            using var logCmd = new SqlCommand("sp_InsertResourceAuditLog", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            logCmd.Parameters.AddWithValue("@ResourceId", resourceId);
            logCmd.Parameters.AddWithValue("@Action", action);
            logCmd.Parameters.AddWithValue("@PerformedById", userId);
            logCmd.Parameters.AddWithValue("@PerformedByName", userName);
            logCmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow);
            logCmd.Parameters.AddWithValue("@Snapshot", snapshot);

            await logCmd.ExecuteNonQueryAsync();
        }

        public async Task<Guid> AddInterviewAsync(Guid resourceId, InterviewCreateRequest dto, Guid userId, string userName)
        {
            var interviewId = Guid.NewGuid(); 
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

           
            using (var cmd = new SqlCommand("sp_AddInterview", conn)
            {
                CommandType = CommandType.StoredProcedure
            })
            {
                cmd.Parameters.AddWithValue("@InterviewId", interviewId);
                cmd.Parameters.AddWithValue("@ResourceId", resourceId);
                cmd.Parameters.AddWithValue("@InterviewScheduledOn", dto.ScheduledOn);
                cmd.Parameters.AddWithValue("@InterviewScheduledBy", dto.ScheduledById);
                cmd.Parameters.AddWithValue("@Interviewers", dto.Interviewers ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Feedback", dto.Feedback ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", dto.Status);

                await cmd.ExecuteNonQueryAsync();
            }

           
            var interviewSnapshot = new InterviewDto
            {
                InterviewId = interviewId,
                ResourceId = resourceId,
                ScheduledOn = dto.ScheduledOn,
                ScheduledById = dto.ScheduledById,
                Interviewers = dto.Interviewers,
                Feedback = dto.Feedback,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            
            await LogResourceAudit(conn, resourceId, "Add_Interview", userId, userName, interviewSnapshot);

            return interviewId;
        }

        public async Task<bool> UnassignQuestionnaireAsync(Guid resourceId, Guid questionnaireId)
        {

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_UnassignQuestionnaireFromResource", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ResourceId", resourceId);
            cmd.Parameters.AddWithValue("@QuestionnaireId", questionnaireId);

            await conn.OpenAsync();
            var rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }


        public async Task<List<InterviewDto>> GetInterviewsByResourceIdAsync(Guid resourceId)
        {
            var interviews = new List<InterviewDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetInterviewsByResourceId", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ResourceId", resourceId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                interviews.Add(new InterviewDto
                {
                    InterviewId = reader.GetGuid(reader.GetOrdinal("InterviewId")),
                    ResourceId = reader.GetGuid(reader.GetOrdinal("ResourceId")),
                    ScheduledOn = reader.GetDateTime(reader.GetOrdinal("InterviewScheduledOn")),
                    ScheduledById = reader.GetGuid(reader.GetOrdinal("InterviewScheduledBy")),
                    ScheduledByName = reader.GetString(reader.GetOrdinal("ScheduledByName")),
                    Interviewers = reader.GetString(reader.GetOrdinal("Interviewers")),
                    Feedback = reader.GetString(reader.GetOrdinal("Feedback")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                });
            }

            return interviews;
        }

        public async Task<bool> UpdateInterviewAsync(Guid interviewId, InterviewUpdateRequest dto, Guid userId, string userName)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_UpdateInterview", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@InterviewId", interviewId);
            cmd.Parameters.AddWithValue("@InterviewScheduledOn", dto.ScheduledOn);
            cmd.Parameters.AddWithValue("@InterviewScheduledBy", dto.ScheduledById);
            cmd.Parameters.AddWithValue("@Interviewers", dto.Interviewers ?? string.Empty);
            cmd.Parameters.AddWithValue("@Feedback", dto.Feedback ?? string.Empty);
            cmd.Parameters.AddWithValue("@Status", dto.Status);
            cmd.Parameters.AddWithValue("@UpdatedById", userId);
            cmd.Parameters.AddWithValue("@UpdatedByName", userName);
            cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            Guid resourceId;
            using (var getCmd = new SqlCommand("SELECT ResourceId FROM Interview WHERE InterviewId = @InterviewId", conn))
            {
                getCmd.Parameters.AddWithValue("@InterviewId", interviewId);
                var result = await getCmd.ExecuteScalarAsync();
                if (result == null || result == DBNull.Value)
                    return false; 

                resourceId = (Guid)result;
            }

          
            await LogResourceAudit(conn, resourceId, "Update_Interview", userId, userName, dto);
            return true; 
        }


        public async Task<bool> SoftDeleteInterviewAsync(Guid interviewId, Guid userId, string userName)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

           
            InterviewDto? interviewSnapshot = null;
            Guid resourceId;

            using (var getCmd = new SqlCommand(@"
        SELECT InterviewId, ResourceId, InterviewScheduledOn, InterviewScheduledBy, 
               Interviewers, Feedback, Status, CreatedAt, UpdatedAt
        FROM Interview
        WHERE InterviewId = @InterviewId", conn))
            {
                getCmd.Parameters.AddWithValue("@InterviewId", interviewId);

                using var reader = await getCmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                    return false; // Not found, no deletion or logging needed

                resourceId = reader.GetGuid(reader.GetOrdinal("ResourceId"));

                interviewSnapshot = new InterviewDto
                {
                    InterviewId = reader.GetGuid(reader.GetOrdinal("InterviewId")),
                    ResourceId = resourceId,
                    ScheduledOn = reader.GetDateTime(reader.GetOrdinal("InterviewScheduledOn")),
                    ScheduledById = reader.GetGuid(reader.GetOrdinal("InterviewScheduledBy")),
                    Interviewers = reader["Interviewers"] as string,
                    Feedback = reader["Feedback"] as string,
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UpdatedAt = reader["UpdatedAt"] as DateTime?
                };
            }

          
            using (var deleteCmd = new SqlCommand("sp_SoftDeleteInterview", conn)
            {
                CommandType = CommandType.StoredProcedure
            })
            {
                deleteCmd.Parameters.AddWithValue("@InterviewId", interviewId);
                await deleteCmd.ExecuteNonQueryAsync();
            }

        
            await LogResourceAudit(conn, resourceId, "SoftDelete_Interview", userId, userName, interviewSnapshot!);

            return true;
        }
        public async Task<List<ChartSegmentDto>> GetExperienceDistributionAsync()
        {
            var list = new List<ChartSegmentDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            // Example bucket logic, adjust ranges as needed
            var query = @"
        SELECT 
            CASE 
                WHEN ExperienceYears < 3 THEN '0-2 years'
                WHEN ExperienceYears BETWEEN 3 AND 5 THEN '3-5 years'
                WHEN ExperienceYears BETWEEN 6 AND 10 THEN '6-10 years'
                ELSE '10+ years'
            END AS ExperienceRange,
            COUNT(*) AS ResourceCount
        FROM Resource
        WHERE IsActive = 1
        GROUP BY 
            CASE 
                WHEN ExperienceYears < 3 THEN '0-2 years'
                WHEN ExperienceYears BETWEEN 3 AND 5 THEN '3-5 years'
                WHEN ExperienceYears BETWEEN 6 AND 10 THEN '6-10 years'
                ELSE '10+ years'
            END";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ChartSegmentDto
                {
                    Label = reader.GetString(0),
                    Count = reader.GetInt32(1)
                });
            }

            return list;
        }
        public async Task<List<ChartSegmentDto>> GetTopTechnologyStacksAsync(int topN = 5)
        {
            var list = new List<ChartSegmentDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var query = $@"
        SELECT TOP (@TopN) 
            t.Name AS TechStack,
            COUNT(*) AS ResourceCount
        FROM ResourceTechnology rt
        INNER JOIN TechnologyStack t ON t.TechId = rt.TechId
        GROUP BY t.Name
        ORDER BY ResourceCount DESC";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TopN", topN);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new ChartSegmentDto
                {
                    Label = reader.GetString(0),
                    Count = reader.GetInt32(1)
                });
            }

            return list;
        }

    }
}
