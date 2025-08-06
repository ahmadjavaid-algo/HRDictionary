using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace HRDictionaryAPI.Services
{
    public class AuditLogService
    {
        private readonly IConfiguration _config;

        public AuditLogService(IConfiguration config)
        {
            _config = config;
        }

        public async Task LogAsync(Guid userId, string action, string entity, Guid entityId, string changes)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_InsertAuditLog", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@ActionType", action);
            cmd.Parameters.AddWithValue("@EntityName", entity);
            cmd.Parameters.AddWithValue("@EntityId", entityId);
            cmd.Parameters.AddWithValue("@Changes", changes ?? (object)DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
