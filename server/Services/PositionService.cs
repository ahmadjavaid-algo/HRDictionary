using System.Data;
using Microsoft.Data.SqlClient;
using HRDictionaryAPI.DTOs;
using Microsoft.Extensions.Configuration;

namespace HRDictionaryAPI.Services
{
    public class PositionService : IPositionService
    {
        private readonly IConfiguration _config;
        public PositionService(IConfiguration config)
        {
            _config = config;
        }
        public async Task<List<OpenPositionDto>> GetAssignedToUserAsync(Guid userId)
        {
            var positions = new Dictionary<Guid, OpenPositionDto>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetOpenPositionsAssignedToUser", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@AssignedTo", userId);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var positionId = reader.GetGuid(reader.GetOrdinal("PositionId"));

                if (!positions.ContainsKey(positionId))
                {
                    positions[positionId] = new OpenPositionDto
                    {
                        PositionId = positionId,
                        Team = reader.GetString(reader.GetOrdinal("Team")),
                        JobDescription = reader.GetString(reader.GetOrdinal("JobDescription")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        Priority = reader.GetString(reader.GetOrdinal("Priority")),
                        ExperienceRequired = reader.GetString(reader.GetOrdinal("ExperienceRequired")),
                        Technologies = new List<string>(),
                        TechIds = new List<Guid>(),

                        AssignedTo = reader.IsDBNull(reader.GetOrdinal("AssignedTo"))
                            ? null
                            : reader.GetGuid(reader.GetOrdinal("AssignedTo")),

                        AssignedToName = reader.IsDBNull(reader.GetOrdinal("AssignedToName"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("AssignedToName"))
                    };
                }

                // ✅ Handle TechNames
                if (!reader.IsDBNull(reader.GetOrdinal("Technologies")))
                {
                    var techString = reader.GetString(reader.GetOrdinal("Technologies"));
                    positions[positionId].Technologies = techString.Split(',').Select(t => t.Trim()).ToList();
                }

                // ✅ Handle TechIds
                if (!reader.IsDBNull(reader.GetOrdinal("TechIds")))
                {
                    var techIdString = reader.GetString(reader.GetOrdinal("TechIds"));
                    positions[positionId].TechIds = techIdString
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(Guid.Parse)
                        .ToList();
                }
            }

            return positions.Values.ToList();
        }


        public async Task<PagedResponseDto<OpenPositionDto>> GetAllOpenPositionsAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var positions = new Dictionary<Guid, OpenPositionDto>();
            int totalCount = 0;

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetOpenPositions", conn)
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
                var positionId = reader.GetGuid(reader.GetOrdinal("PositionId"));
                if (!positions.ContainsKey(positionId))
                {
                    positions[positionId] = new OpenPositionDto
                    {
                        PositionId = positionId,
                        ExperienceRequired = reader.GetString(reader.GetOrdinal("ExperienceRequired")),
                        Team = reader.GetString(reader.GetOrdinal("Team")),
                        JobDescription = reader.GetString(reader.GetOrdinal("JobDescription")),
                        Priority = reader.GetString(reader.GetOrdinal("Priority")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        Technologies = new List<string>(),

                        AssignedTo = reader.IsDBNull(reader.GetOrdinal("AssignedTo"))
                            ? null
                            : reader.GetGuid(reader.GetOrdinal("AssignedTo")),

                        AssignedToName = reader.IsDBNull(reader.GetOrdinal("AssignedToName"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("AssignedToName"))
                    };
                }

                if (!reader.IsDBNull(reader.GetOrdinal("Technologies")))
                {
                    var techString = reader.GetString(reader.GetOrdinal("Technologies"));
                    positions[positionId].Technologies = techString.Split(',').Select(t => t.Trim()).ToList();
                }
            }

            // Read total count from second result set
            if (await reader.NextResultAsync() && await reader.ReadAsync())
            {
                totalCount = reader.GetInt32(0);
            }

            return new PagedResponseDto<OpenPositionDto>
            {
                Items = positions.Values.ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        public async Task<OpenPositionDto?> GetByIdAsync(Guid positionId)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            using var cmd = new SqlCommand("sp_GetOpenPositionById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PositionId", positionId);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            var dto = new OpenPositionDto
            {
                PositionId = reader.GetGuid(reader.GetOrdinal("PositionId")),
                ExperienceRequired = reader.GetString(reader.GetOrdinal("ExperienceRequired")),
                Team = reader.GetString(reader.GetOrdinal("Team")),
                JobDescription = reader.GetString(reader.GetOrdinal("JobDescription")),
                Priority = reader.GetString(reader.GetOrdinal("Priority")),
                Status = reader.GetString(reader.GetOrdinal("Status")),

                Technologies = reader.GetString(reader.GetOrdinal("Technologies"))
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(t => t.Trim()).ToList(),

                TechIds = reader.GetString(reader.GetOrdinal("TechIds"))
                     .Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(Guid.Parse).ToList(),

                AssignedTo = reader.IsDBNull(reader.GetOrdinal("AssignedTo"))
                    ? null
                    : reader.GetGuid(reader.GetOrdinal("AssignedTo")),

                AssignedToName = reader.IsDBNull(reader.GetOrdinal("AssignedToName"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("AssignedToName"))
            };

            return dto;
        }


        public async Task<Guid> CreateAsync(OpenPositionCreateRequest request)
        {
            var positionId = Guid.NewGuid(); // Generate PositionId here

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_CreateOpenPosition", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            // ✅ Pass the generated ID into the stored procedure
            cmd.Parameters.AddWithValue("@PositionId", positionId);
            cmd.Parameters.AddWithValue("@ExperienceRequired", request.ExperienceRequired);
            cmd.Parameters.AddWithValue("@Team", request.Team);
            cmd.Parameters.AddWithValue("@JobDescription", request.JobDescription);
            cmd.Parameters.AddWithValue("@Priority", request.Priority);
            cmd.Parameters.AddWithValue("@Status", request.Status);
            cmd.Parameters.AddWithValue("@CreatedBy", request.CreatedBy);
            cmd.Parameters.AddWithValue("@AssignedTo", (object?)request.AssignedTo ?? DBNull.Value);


            var techIdString = request.TechIds != null && request.TechIds.Any()
                ? string.Join(",", request.TechIds)
                : null;
            cmd.Parameters.AddWithValue("@TechIds", (object?)techIdString ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();

            return positionId; // ✅ Always return the same ID inserted in DB
        }



        public async Task<bool> UpdateAsync(Guid positionId, OpenPositionUpdateRequest request)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_UpdateOpenPosition", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PositionId", positionId);
            cmd.Parameters.AddWithValue("@ExperienceRequired", request.ExperienceRequired);
            cmd.Parameters.AddWithValue("@Team", request.Team);
            cmd.Parameters.AddWithValue("@JobDescription", request.JobDescription);
            cmd.Parameters.AddWithValue("@Priority", request.Priority);
            cmd.Parameters.AddWithValue("@Status", request.Status);
            cmd.Parameters.AddWithValue("@AssignedTo", (object?)request.AssignedTo ?? DBNull.Value);


            // ✅ Pass TechIds as comma-separated string if any, else null
            var techIdString = request.TechIds != null && request.TechIds.Any()
                ? string.Join(",", request.TechIds)
                : null;

            cmd.Parameters.AddWithValue("@TechIds", (object?)techIdString ?? DBNull.Value);

            var affected = await cmd.ExecuteNonQueryAsync();
            return true;
        }


        public async Task<bool> DeleteAsync(Guid positionId)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("sp_DeleteOpenPosition", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PositionId", positionId);
            var affected = await cmd.ExecuteNonQueryAsync();
            return true;
        }
    }
}
