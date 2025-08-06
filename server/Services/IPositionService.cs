using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Services
{
    public interface IPositionService
    {
        Task<List<OpenPositionDto>> GetAssignedToUserAsync(Guid userId);
        Task<PagedResponseDto<OpenPositionDto>> GetAllOpenPositionsAsync(int page, int size, string? search);
        Task<OpenPositionDto?> GetByIdAsync(Guid positionId);
        Task<Guid> CreateAsync(OpenPositionCreateRequest request);
        Task<bool> UpdateAsync(Guid positionId, OpenPositionUpdateRequest request);
        Task<bool> DeleteAsync(Guid positionId);
    }
}
