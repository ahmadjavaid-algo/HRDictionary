using HRDictionaryAPI.Data;
using HRDictionaryAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HRDictionaryAPI.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateUserAsync(ApplicationUser user)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_CreateUser @UserId, @FullName, @Email, @PasswordHash, @Role, @IsActive",
                new SqlParameter("@UserId", user.UserId),
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@IsActive", user.IsActive)
            );
        }

        public async Task<ApplicationUser?> ValidateUserAsync(string email)
        {
            var result = await _context.ApplicationUsers
                .FromSqlRaw("EXEC sp_ValidateUser @Email", new SqlParameter("@Email", email))
                .AsNoTracking()
                .ToListAsync();

            return result.FirstOrDefault();
        }

    }
}
