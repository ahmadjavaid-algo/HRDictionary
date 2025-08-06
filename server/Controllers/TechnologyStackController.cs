using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Controllers
{
    [Authorize(Roles = "Admin,HR,Developer")]
    [ApiController]
    [Route("api/[controller]")]
    public class TechnologyStackController : ControllerBase
    {
        private readonly IConfiguration _config;

        public TechnologyStackController(IConfiguration config)
        {
            _config = config;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(TechnologyCreateRequest request)
        {
            var techId = Guid.NewGuid();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_InsertTechnology", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TechId", techId);
            cmd.Parameters.AddWithValue("@Name", request.Name);
            cmd.Parameters.AddWithValue("@IsActive", true);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            
            return Ok(new { message = "Technology created" });
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, TechnologyCreateRequest request)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_UpdateTechnology", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TechId", id);
            cmd.Parameters.AddWithValue("@Name", request.Name);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "Technology updated" });
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_DeleteTechnology", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TechId", id);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return Ok(new { message = "Technology deleted" });
        }

        // ✅ GET with pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = new List<TechnologyStackDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetTechnologyStacksPaged", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new TechnologyStackDto
                {
                    TechId = reader.GetGuid(0),
                    Name = reader.GetString(1)
                });
            }

            return Ok(result);
        }
        [HttpGet("dropdown")]
        [Authorize(Roles = "Admin,HR,Developer")]
        public async Task<IActionResult> GetForDropdown([FromQuery] string? searchTerm = null)
        {
            var result = new List<TechnologyStackDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetTechnologyStacksForDropdown", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@SearchTerm", (object?)searchTerm ?? DBNull.Value);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new TechnologyStackDto
                {
                    TechId = reader.GetGuid(0),
                    Name = reader.GetString(1)
                });
            }

            return Ok(result);
        }

    }
}
