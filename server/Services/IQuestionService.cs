using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Services
{
    public interface IQuestionService
    {
        Task<Guid> AddQuestionAsync(QuestionCreateRequest questionDto);
        Task UpdateQuestionAsync(Guid questionId, QuestionUpdateRequest questionDto);

        Task DeleteQuestionAsync(Guid questionId);
    }
}
