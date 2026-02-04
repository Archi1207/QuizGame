using Microsoft.AspNetCore.Mvc;
using QuizGame.API.Models;
using QuizGame.API.Services;

namespace QuizGame.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuestionsController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Question>>> GetAllQuestions()
        {
            var questions = await _quizService.GetAllQuestionsAsync();
            return Ok(questions);
        }

        [HttpGet("category/{category}")]
        public async Task<ActionResult<List<Question>>> GetQuestionsByCategory(string category)
        {
            var questions = await _quizService.GetQuestionsByCategoryAsync(category);
            return Ok(questions);
        }

        [HttpGet("difficulty/{difficulty}")]
        public async Task<ActionResult<List<Question>>> GetQuestionsByDifficulty(int difficulty)
        {
            if (difficulty < 1 || difficulty > 5)
                return BadRequest("Difficulty must be between 1 and 5");
            var questions = await _quizService.GetQuestionsByDifficultyAsync(difficulty);
            return Ok(questions);
        }

        [HttpGet("category/{category}/difficulty/{difficulty}")]
        public async Task<ActionResult<List<Question>>> GetQuestionsByCategoryAndDifficulty(string category, int difficulty)
        {
            if (difficulty < 1 || difficulty > 5)
                return BadRequest("Difficulty must be between 1 and 5");
            var questions = await _quizService.GetQuestionsByCategoryAndDifficultyAsync(category, difficulty);
            return Ok(questions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestionById(int id)
        {
            var question = await _quizService.GetQuestionByIdAsync(id);
            if (question == null)
                return NotFound();
            return Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult<Question>> AddQuestion([FromBody] Question question)
        {
            var result = await _quizService.AddQuestionAsync(question);
            return CreatedAtAction(nameof(GetQuestionById), new { id = result.Id }, result);
        }
    }
}
