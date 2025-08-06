using HRDictionaryAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
[ApiController]
[Route("api/[controller]")]
public class QuestionnaireController : ControllerBase
{
    private readonly IQuestionnaireService _questionnaireService;

    public QuestionnaireController(IQuestionnaireService questionnaireService)
    {
        _questionnaireService = questionnaireService;
    }
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _questionnaireService.GetAllAsync();
        return Ok(result);
    }




    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int size = 10, [FromQuery] string? search = null)
    {
        var items = await _questionnaireService.GetPagedAsync(page, size, search);
        var total = await _questionnaireService.GetTotalCountAsync(search);
        return Ok(new { items, totalCount = total });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var data = await _questionnaireService.GetByIdAsync(id);
        return data == null ? NotFound() : Ok(data);
    }

    [Authorize(Roles = "Admin,HR")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QuestionnaireCreateDto dto)
    {
        var userId = GetCurrentUserId();

        var questionnaireId = await _questionnaireService.CreateAsync(dto, userId);
        return Ok(new { message = "Questionnaire created", questionnaireId });
       
    }



    [Authorize(Roles = "Admin,HR")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, QuestionnaireUpdateDto dto)
    {
        var updated = await _questionnaireService.UpdateAsync(id, dto);
        return NoContent(); // Always return 204
    }


    [Authorize(Roles = "Admin,HR")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _questionnaireService.DeleteAsync(id);
        return NoContent();
    }
    private Guid GetCurrentUserId() =>
    Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

    private string GetCurrentUserName() =>
        User.Identity?.Name ?? "Unknown";
}
