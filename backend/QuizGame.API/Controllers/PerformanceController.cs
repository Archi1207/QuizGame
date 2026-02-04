using Microsoft.AspNetCore.Mvc;
using QuizGame.API.Models;
using QuizGame.API.Services;

namespace QuizGame.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceService _performanceService;

        public PerformanceController(IPerformanceService performanceService)
        {
            _performanceService = performanceService;
        }

        [HttpPost("record")]
        public async Task<ActionResult<UserPerformance>> RecordPerformance([FromBody] UserPerformance performance)
        {
            if (performance == null)
                return BadRequest("Performance data is required");

            var result = await _performanceService.RecordPerformanceAsync(performance);
            return CreatedAtAction(nameof(GetUserPerformance), new { userId = result.UserId }, result);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<UserPerformance>>> GetUserPerformance(string userId)
        {
            var performances = await _performanceService.GetUserPerformanceAsync(userId);
            return Ok(performances);
        }

        [HttpGet("user/{userId}/recent")]
        public async Task<ActionResult<List<UserPerformance>>> GetRecentPerformance(string userId, [FromQuery] int days = 30)
        {
            var performances = await _performanceService.GetRecentPerformanceAsync(userId, days);
            return Ok(performances);
        }

        [HttpGet("user/{userId}/best")]
        public async Task<ActionResult<UserPerformance>> GetBestPerformance(string userId)
        {
            var performance = await _performanceService.GetBestPerformanceAsync(userId);
            if (performance == null)
                return NotFound("No performance data found for this user");
            return Ok(performance);
        }

        [HttpGet("user/{userId}/average")]
        public async Task<ActionResult<object>> GetAverageScore(string userId)
        {
            var averageScore = await _performanceService.GetAverageScoreAsync(userId);
            return Ok(new { userId, averageScore });
        }
    }
}
