using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HRDictionaryAPI.Services;
using HRDictionaryAPI.DTOs;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace HRDictionaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,HR,Developer")]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AuditLogService _audit;

        public UsersController(IConfiguration config, AuditLogService audit)
        {
            _config = config;
            _audit = audit;
        }
        [HttpGet("crash")]
        public IActionResult Crash()
        {
            // This will cause a runtime exception
            throw new Exception("This is a test exception from /api/test/crash");
        }
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetUsersForDropdown()
        {
            var users = new List<object>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand(@"
        SELECT UserId, FullName 
        FROM ApplicationUsers 
        WHERE IsActive = 1 
        ORDER BY FullName", conn);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new
                {
                    UserId = reader.GetGuid(0),
                    FullName = reader.GetString(1)
                });
            }

            return Ok(users);
        }

        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateRequest dto)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

           
            using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM ApplicationUsers WHERE Email = @Email", conn))
            {
                checkCmd.Parameters.AddWithValue("@Email", dto.Email);
                var exists = (int)await checkCmd.ExecuteScalarAsync() > 0;
                if (exists)
                    return Conflict(new { message = "Email already exists." });
            }

            var userId = Guid.NewGuid();
            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            using (var cmd = new SqlCommand("sp_InsertUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                cmd.Parameters.AddWithValue("@Email", dto.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", hash);
                cmd.Parameters.AddWithValue("@Role", dto.Role);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                await cmd.ExecuteNonQueryAsync();
            }

            var snapshot = JsonSerializer.Serialize(new { dto.FullName, dto.Email, dto.Role });

            await _audit.LogAsync(GetCurrentUserId(), "Create", GetCurrentUserName(), userId, $"Created user: {snapshot}");

            return Ok(new { message = "User created" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UserUpdateRequest dto)
        {
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            if (currentUserId != id && currentUserRole != "Admin")
                return Forbid();

            string roleToUpdate = currentUserRole == "Admin" ? dto.Role : await GetUserRoleById(id);

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            // ✅ Check if the email exists for another user
            using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM ApplicationUsers WHERE Email = @Email AND UserId != @UserId", conn))
            {
                checkCmd.Parameters.AddWithValue("@Email", dto.Email);
                checkCmd.Parameters.AddWithValue("@UserId", id);
                var exists = (int)await checkCmd.ExecuteScalarAsync() > 0;
                if (exists)
                    return Conflict(new { message = "Email already in use by another user." });
            }

            using (var cmd = new SqlCommand("sp_UpdateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", id);
                cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                cmd.Parameters.AddWithValue("@Email", dto.Email);
                cmd.Parameters.AddWithValue("@Role", roleToUpdate);

                await cmd.ExecuteNonQueryAsync();
            }

            var snapshot = JsonSerializer.Serialize(new { dto.FullName, dto.Email, Role = roleToUpdate });

            await _audit.LogAsync(currentUserId, "Update", GetCurrentUserName(), id, $"Updated user: {snapshot}");

            return Ok(new { message = "User updated" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var before = await GetUserById(id);

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_SoftDeleteUser", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", id);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            var snapshot = JsonSerializer.Serialize(before);

            await _audit.LogAsync(
                GetCurrentUserId(),
                "SoftDelete",
                GetCurrentUserName(),
                id,
                $"Soft deleted user: {snapshot}"
            );

            return Ok(new { message = "User deleted" });
        }

        [HttpGet]
        public async Task<IActionResult> List(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null)
        {
            var users = new List<UserListDto>();
            int totalCount = 0;

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetUsersWithPagination", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);
            cmd.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? DBNull.Value : searchTerm);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            // First result: users
            while (await reader.ReadAsync())
            {
                users.Add(new UserListDto
                {
                    UserId = reader.GetGuid(reader.GetOrdinal("UserId")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                });
            }

            // Second result: total count
            if (await reader.NextResultAsync() && await reader.ReadAsync())
            {
                totalCount = reader.GetInt32(0);
            }

            return Ok(new
            {
                items = users,
                totalCount,
                pageNumber,
                pageSize
            });
        }

        [HttpPut("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(Guid id, ChangePasswordRequest dto)
        {
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            // Only allow if self or Admin
            if (currentUserId != id && currentUserRole != "Admin")
                return Forbid();

            // 🔒 Verify old password only if user is changing their own password
            if (currentUserRole != "Admin")
            {
                var storedHash = await GetUserPasswordHashById(id);
                if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, storedHash))
                    return BadRequest("Old password is incorrect");
            }

            var newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("UPDATE ApplicationUsers SET PasswordHash = @PasswordHash WHERE UserId = @UserId", conn);

            cmd.Parameters.AddWithValue("@UserId", id);
            cmd.Parameters.AddWithValue("@PasswordHash", newHash);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            var snapshot = JsonSerializer.Serialize(new
            {
                ChangedBy = GetCurrentUserName(),
                TargetUserId = id,
                Change = "Password updated"
            });

            await _audit.LogAsync(
                currentUserId,
                "ChangePassword",
                GetCurrentUserName(),
                id,
                snapshot
            );

            return Ok(new { message = "Password updated!" });
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetDashboardStats", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            // Result 1: Total Users
            int totalUsers = 0;
            if (await reader.ReadAsync())
                totalUsers = reader.GetInt32(0);

            // Result 2: Users by Role
            var roles = new Dictionary<string, int>();
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    string role = reader.GetString(0);
                    int count = reader.GetInt32(1);
                    roles[role] = count;
                }
            }

            // Result 3: Active Resources
            int activeResources = 0;
            if (await reader.NextResultAsync())
            {
                if (await reader.ReadAsync())
                    activeResources = reader.GetInt32(0);
            }

            return Ok(new
            {
                totalUsers,
                activeResources,
                roles
            });
        }


        // 🔧 Helpers
        private async Task<string> GetUserPasswordHashById(Guid id)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("SELECT PasswordHash FROM ApplicationUsers WHERE UserId = @UserId", conn);

            cmd.Parameters.AddWithValue("@UserId", id);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? "";
        }

        private Guid GetCurrentUserId()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
        }

        private string GetCurrentUserName()
        {
            return User.Identity?.Name ?? "Unknown";
        }

        private string GetCurrentUserRole()
        {
            return User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value ?? "Unknown";
        }

        private async Task<object> GetUserById(Guid id)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand(@"
                SELECT FullName, Email, Role, IsActive 
                FROM ApplicationUsers 
                WHERE UserId=@UserId", conn);

            cmd.Parameters.AddWithValue("@UserId", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new
                {
                    FullName = reader.GetString(0),
                    Email = reader.GetString(1),
                    Role = reader.GetString(2),
                    IsActive = reader.GetBoolean(3)
                };
            }

            return null;
        }

        private async Task<string> GetUserRoleById(Guid id)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("SELECT Role FROM ApplicationUsers WHERE UserId = @UserId", conn);

            cmd.Parameters.AddWithValue("@UserId", id);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString() ?? "Unknown";
        }
    }
}
