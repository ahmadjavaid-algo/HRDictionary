using HRDictionaryAPI.DTOs;
using HRDictionaryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text.Json;
namespace HRDictionaryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpenPositionsController : ControllerBase
    {
        private readonly IPositionService _positionService;

        public OpenPositionsController(IPositionService positionService)
        {
            _positionService = positionService;
        }
 


        // GET: api/OpenPositions
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery(Name = "PageNumber")] int pageNumber = 1,
            [FromQuery(Name = "PageSize")] int pageSize = 10,
            [FromQuery(Name = "SearchTerm")] string? searchTerm = null)
        {
            var result = await _positionService.GetAllOpenPositionsAsync(pageNumber, pageSize, searchTerm);
            return Ok(result);
        }


        // GET: api/OpenPositions/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _positionService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST: api/OpenPositions
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OpenPositionCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _positionService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id }, new { PositionId = id });
        }

        // PUT: api/OpenPositions/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] OpenPositionUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _positionService.UpdateAsync(id, request);
            if (!success)
                return NotFound(new { message = "Open Position not found." });

            return Ok(new { message = "Open Position updated successfully." });
        }


        // DELETE: api/OpenPositions/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _positionService.DeleteAsync(id);
            if (!success) return NotFound();

            return Ok(new { message = "Open Position DELETED" });
        }
        [HttpGet("my-assigned")]
        [Authorize]
        public async Task<IActionResult> GetAssignedToMe()
        {
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            var positions = await _positionService.GetAssignedToUserAsync(userId);
            return Ok(positions);
        }

        private Guid GetCurrentUserId()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier);
            return claim != null ? Guid.Parse(claim.Value) : Guid.Empty;
        }

    }
}
