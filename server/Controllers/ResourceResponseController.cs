using Microsoft.AspNetCore.Mvc;
using HRDictionaryAPI.DTOs;
using HRDictionaryAPI.Services;

namespace HRDictionaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourceResponseController : ControllerBase
    {
        private readonly IResourceResponseService _responseService;

        public ResourceResponseController(IResourceResponseService responseService)
        {
            _responseService = responseService ?? throw new ArgumentNullException(nameof(responseService));
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitResponse([FromBody] ResourceResponseSubmissionDto submission)
        {
            if (submission == null || submission.Responses == null || !submission.Responses.Any())
            {
                return BadRequest(new
                {
                    error = "Invalid submission",
                    detail = "Submission or Responses cannot be null or empty"
                });
            }

            try
            {
                var success = await _responseService.SubmitResponsesAsync(submission);

                if (success)
                {
                    return Ok(new { message = "Responses submitted successfully." });
                }

                return StatusCode(500, new
                {
                    error = "Server error",
                    detail = "Failed to save responses for unknown reasons"
                });
            }
            catch (Exception ex)
            {
                // Log full stack trace (already in console output for development)
                Console.WriteLine("🔥 ERROR OCCURRED:");
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new
                {
                    error = "Exception",
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateResponse([FromBody] ResourceResponseSubmissionDto submission)
        {
            var success = await _responseService.UpdateResponsesAsync(submission);
            return Ok(new { message = "✅ Responses updated." });

        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteResponse([FromQuery] Guid responseId)
        {
            try
            {
                var success = await _responseService.DeleteResponseByIdAsync(responseId);
                return success ? Ok("🗑️ Response deleted.") : StatusCode(500, "❌ Failed to delete response.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Controller error: " + ex.Message);
                return StatusCode(500, $"❌ Error: {ex.Message}");
            }
        }
        [HttpGet("get")]
        public async Task<IActionResult> GetResponse([FromQuery] Guid questionnaireId, Guid questionId, Guid resourceId, Guid respondedBy)
        {
            try
            {
                var response = await _responseService.GetResponseAsync(questionnaireId, questionId, resourceId, respondedBy);
                if (response == null)
                    return NotFound("⚠️ No response found.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error fetching response: " + ex.Message);
                return StatusCode(500, "❌ Failed to fetch response.");
            }
        }


    }
}
