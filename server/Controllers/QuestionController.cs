using Microsoft.AspNetCore.Mvc;
using HRDictionaryAPI.DTOs;
using HRDictionaryAPI.Services;

namespace HRDictionaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion([FromBody] QuestionCreateRequest dto)
        {
            var id = await _questionService.AddQuestionAsync(dto);
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(Guid id, [FromBody] QuestionUpdateRequest dto)
        {
            await _questionService.UpdateQuestionAsync(id, dto);
            return NoContent(); // 204 No Content is typical for successful PUT
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            await _questionService.DeleteQuestionAsync(id);
            return NoContent();
        }
    }
}
