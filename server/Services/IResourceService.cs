using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Services
{
    public interface IResourceService
    {
        Task<PagedResponseDto<ResourceListDto>> GetAllResourcesWithPaginationAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<Guid> CreateResourceAsync(ResourceCreateRequest request, Guid userId, string userName);
        Task<bool> UpdateResourceAsync(Guid id, ResourceUpdateRequest request, Guid userId, string userName);
        Task SoftDeleteResourceAsync(Guid id, Guid userId, string userName);
        Task<Guid> AddInterviewAsync(Guid resourceId, InterviewCreateRequest dto, Guid userId, string userName);
        Task<List<InterviewDto>> GetInterviewsByResourceIdAsync(Guid resourceId);
        Task<bool> UpdateInterviewAsync(Guid interviewId, InterviewUpdateRequest dto, Guid userId, string userName);
        Task<bool> SoftDeleteInterviewAsync(Guid interviewId, Guid userId, string userName);
        Task<List<QuestionnaireDto>> GetAssignedQuestionnairesAsync(Guid resourceId);
        Task<bool> UnassignQuestionnaireAsync(Guid resourceId, Guid questionnaireId);
        Task<List<ChartSegmentDto>> GetExperienceDistributionAsync();
        Task<List<ChartSegmentDto>> GetTopTechnologyStacksAsync(int topN = 5);
    }
}
