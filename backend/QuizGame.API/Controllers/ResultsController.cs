using Microsoft.AspNetCore.Mvc;
using QuizGame.API.Models;
using QuizGame.API.Services;

namespace QuizGame.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public ResultsController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpPost]
        public async Task<ActionResult<QuizResult>> SaveResult([FromBody] QuizResult result)
        {
            if (string.IsNullOrWhiteSpace(result.PlayerName))
                return BadRequest("Player name is required");

            var savedResult = await _quizService.SaveQuizResultAsync(result);
            return CreatedAtAction(nameof(GetLeaderboard), new { category = result.Category }, savedResult);
        }

        [HttpGet("leaderboard")]
        public async Task<ActionResult<List<QuizResult>>> GetLeaderboard([FromQuery] string? category = null)
        {
            var leaderboard = await _quizService.GetLeaderboardAsync(category);
            return Ok(leaderboard);
        }

        [HttpGet("player/{playerName}")]
        public async Task<ActionResult<QuizResult>> GetPlayerResult(string playerName, [FromQuery] string category)
        {
            var result = await _quizService.GetPlayerResultAsync(playerName, category);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}
