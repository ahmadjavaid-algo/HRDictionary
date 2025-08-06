using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HRDictionaryAPI.Services;
using HRDictionaryAPI.DTOs;
using System.Security.Claims;
using System.Text.Json;

namespace HRDictionaryAPI.Controllers
{
    [Authorize(Roles = "Admin,HR,Developer")]
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourcesController(IResourceService service)
        {
            _resourceService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetResources([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? searchTerm = null)
        {
            var result = await _resourceService.GetAllResourcesWithPaginationAsync(pageNumber, pageSize, searchTerm);
            return Ok(result);
        }
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        public async Task<IActionResult> Create(
    [FromForm] string fullName,
    [FromForm] string email,
    [FromForm] int age,
    [FromForm] decimal experienceYears,
    [FromForm] string technologies,
    [FromForm] string questionnaireIds, // ✅ New parameter
    IFormFile? resumeFile)
        {
            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();

            var techList = JsonSerializer.Deserialize<List<TechAssignment>>(technologies);
            var questionnaires = JsonSerializer.Deserialize<List<Guid>>(questionnaireIds); // ✅ Parse

            var request = new ResourceCreateRequest
            {
                FullName = fullName,
                Email = email,
                Age = age,
                ExperienceYears = experienceYears,
                Technologies = techList!,
                ResumePath = null,
                QuestionnaireIds = questionnaires! // ✅ Add to request
            };

            if (resumeFile != null && resumeFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Resumes");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{resumeFile.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await resumeFile.CopyToAsync(stream);

                request.ResumePath = Path.Combine("Uploads", "Resumes", uniqueFileName);
            }

            var id = await _resourceService.CreateResourceAsync(request, userId, userName);
            return Ok(new { message = "Resource created", resourceId = id });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromForm] string fullName,
            [FromForm] string email,
            [FromForm] int age,
            [FromForm] decimal experienceYears,
            [FromForm] string technologies,
            [FromForm] string questionnaireIds, // ✅ New
            [FromForm] IFormFile? resumeFile,
            [FromForm] string? resumePath)
        {
            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();

            List<TechAssignment>? techList;
            try
            {
                techList = JsonSerializer.Deserialize<List<TechAssignment>>(technologies);
            }
            catch (JsonException ex)
            {
                return BadRequest(new { message = "Invalid technologies format", details = ex.Message });
            }

            List<Guid>? questionnaires;
            try
            {
                questionnaires = JsonSerializer.Deserialize<List<Guid>>(questionnaireIds);
            }
            catch (JsonException ex)
            {
                return BadRequest(new { message = "Invalid questionnaire list format", details = ex.Message });
            }

            string? resolvedResumePath = null;
            if (resumeFile != null && resumeFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Resumes");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{resumeFile.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                await using var stream = new FileStream(filePath, FileMode.Create);
                await resumeFile.CopyToAsync(stream);

                resolvedResumePath = Path.Combine("Uploads", "Resumes", uniqueFileName);
            }
            else if (!string.IsNullOrWhiteSpace(resumePath))
            {
                resolvedResumePath = resumePath;
            }

            var request = new ResourceUpdateRequest
            {
                FullName = fullName,
                Email = email,
                Age = age,
                ExperienceYears = experienceYears,
                Technologies = techList!,
                ResumePath = resolvedResumePath,
                QuestionnaireIds = questionnaires! // ✅ Add here
            };

            var updated = await _resourceService.UpdateResourceAsync(id, request, userId, userName);
            return updated
                ? Ok(new { message = "Resource updated" })
                : NotFound(new { message = "Resource not found" });
        }


        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            await _resourceService.SoftDeleteResourceAsync(id, GetCurrentUserId(), GetCurrentUserName());
            return Ok("Resource soft-deleted");
        }

        [HttpGet("{resourceId}/interviews")]
        public async Task<IActionResult> GetInterviewsByResourceId(Guid resourceId)
        {
            var result = await _resourceService.GetInterviewsByResourceIdAsync(resourceId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPost("{resourceId}/interviews")]
        public async Task<IActionResult> AddInterview(Guid resourceId, [FromBody] InterviewCreateRequest dto)
        {
            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var interviewId = await _resourceService.AddInterviewAsync(resourceId, dto, userId, userName);
            return Ok(new { message = "Interview added", InterviewId = interviewId });
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpPut("interviews/{interviewId}")]
        public async Task<IActionResult> UpdateInterview(Guid interviewId, [FromBody] InterviewUpdateRequest dto)
        {
            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var updated = await _resourceService.UpdateInterviewAsync(interviewId, dto, userId, userName);
            return updated ? Ok("Interview updated") : NotFound();
        }

        [Authorize(Roles = "Admin,HR")]
        [HttpDelete("interviews/{interviewId}")]
        public async Task<IActionResult> DeleteInterview(Guid interviewId)
        {
            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var deleted = await _resourceService.SoftDeleteInterviewAsync(interviewId, userId, userName);
            return deleted ? Ok("Interview soft-deleted") : NotFound();
        }
        [HttpGet("{resourceId}/questionnaires")]
        public async Task<IActionResult> GetAssignedQuestionnaires(Guid resourceId)
        {
            var assigned = await _resourceService.GetAssignedQuestionnairesAsync(resourceId);
            return Ok(assigned);
        }
        [HttpDelete("{resourceId}/questionnaires/{questionnaireId}")]
        public async Task<IActionResult> UnassignQuestionnaire(Guid resourceId, Guid questionnaireId)
        {
            var success = await _resourceService.UnassignQuestionnaireAsync(resourceId, questionnaireId);
            if (!success)
                return NotFound("Assignment not found or already removed");

            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("chart/experience")]
        public async Task<ActionResult<List<ChartSegmentDto>>> GetExperienceChart()
        {
            var data = await _resourceService.GetExperienceDistributionAsync();
            return Ok(data);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("chart/techstacks")]
        public async Task<ActionResult<List<ChartSegmentDto>>> GetTechStackChart()
        {
            var data = await _resourceService.GetTopTechnologyStacksAsync();
            return Ok(data);
        }


        private Guid GetCurrentUserId() =>
            Guid.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        private string GetCurrentUserName() =>
            User.Identity?.Name ?? "Unknown";
    }
}
