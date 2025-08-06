using HRDictionaryAPI.DTOs;

namespace HRDictionaryAPI.Services
{
    public interface IQuestionOptionService
    {
        Task<Guid> AddOptionAsync(Guid questionId, QuestionOptionCreateRequest dto);
        Task UpdateOptionAsync(Guid OptionId, QuestionOptionUpdateRequest dto);

        Task DeleteOptionAsync(Guid optionId);
        Task<QuestionOptionDto?> GetByIdAsync(Guid id);

    }
}
