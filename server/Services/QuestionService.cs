using System.Data;
using System.Data.SqlClient;
using Dapper;
using HRDictionaryAPI.DTOs;
using Microsoft.Extensions.Configuration;

namespace HRDictionaryAPI.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IConfiguration _config;

        public QuestionService(IConfiguration config)
        {
            _config = config;
        }

        private IDbConnection CreateConnection() =>
            new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public async Task<Guid> AddQuestionAsync(QuestionCreateRequest dto)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@QuestionnaireId", dto.QuestionnaireId);
            parameters.Add("@Text", dto.Text);
            parameters.Add("@Type", dto.Type);
            parameters.Add("@Order", dto.Order);
            parameters.Add("@QuestionId", dbType: DbType.Guid, direction: ParameterDirection.Output);

            await connection.ExecuteAsync("sp_AddQuestion", parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<Guid>("@QuestionId"); // ✅ Use the actual inserted value
        }




        public async Task UpdateQuestionAsync(Guid questionId, QuestionUpdateRequest dto)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@QuestionId", questionId); // From route
            parameters.Add("@Text", dto.Text);
            parameters.Add("@Type", dto.Type);
            parameters.Add("@Order", dto.Order);
            parameters.Add("@UpdatedAt", DateTime.UtcNow);

            await connection.ExecuteAsync("sp_UpdateQuestion", parameters, commandType: CommandType.StoredProcedure);
        }


        public async Task DeleteQuestionAsync(Guid questionId)
        {
            using var connection = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@QuestionId", questionId);

            await connection.ExecuteAsync("sp_DeleteQuestion", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
