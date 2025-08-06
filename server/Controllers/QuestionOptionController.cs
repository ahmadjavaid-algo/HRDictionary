using Microsoft.AspNetCore.Mvc;
using HRDictionaryAPI.DTOs;
using HRDictionaryAPI.Services;

namespace HRDictionaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionOptionController : ControllerBase
    {
        private readonly IQuestionOptionService _optionService;

        public QuestionOptionController(IQuestionOptionService optionService)
        {
            _optionService = optionService;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var option = await _optionService.GetByIdAsync(id);
            if (option == null)
                return NotFound();

            return Ok(option);
        }

        [HttpPost("{questionId}")]
        public async Task<IActionResult> AddOption(Guid questionId, [FromBody] QuestionOptionCreateRequest dto)
        {
            var optionId = await _optionService.AddOptionAsync(questionId, dto);
            return CreatedAtAction(nameof(GetById), new { id = optionId }, new { optionId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOption(Guid id, [FromBody] QuestionOptionUpdateRequest request)
        {

            await _optionService.UpdateOptionAsync(id,request);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOption(Guid id)
        {
            await _optionService.DeleteOptionAsync(id);
            return NoContent();
        }
        
    }
}
