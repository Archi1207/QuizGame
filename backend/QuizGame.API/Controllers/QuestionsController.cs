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
        private readonly ILogger<QuestionsController> _logger;

        public QuestionsController(IQuizService quizService, ILogger<QuestionsController> logger)
        {
            _quizService = quizService;
            _logger = logger;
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

        [HttpGet("random")]
        public async Task<ActionResult<List<Question>>> GetRandomQuestions([FromQuery] int count = 10, [FromQuery] string? category = null, [FromQuery] int? difficulty = null)
        {
            var allQuestions = await _quizService.GetAllQuestionsAsync();
            
            // Filter by category
            if (!string.IsNullOrEmpty(category))
                allQuestions = allQuestions.Where(q => q.Category == category).ToList();
            
            // Filter by difficulty
            if (difficulty.HasValue && difficulty.Value >= 1 && difficulty.Value <= 5)
                allQuestions = allQuestions.Where(q => q.DifficultyLevel == difficulty.Value).ToList();

            // Get random questions
            var random = new Random();
            var randomQuestions = allQuestions.OrderBy(x => random.Next()).Take(count).ToList();
            
            return Ok(randomQuestions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestionById(string id)
        {
            var question = await _quizService.GetQuestionByIdAsync(id);
            if (question == null)
                return NotFound("Question not found");
            return Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult<Question>> AddQuestion([FromBody] Question question)
        {
            if (string.IsNullOrWhiteSpace(question.Text))
                return BadRequest("Question text is required");
            
            var result = await _quizService.AddQuestionAsync(question);
            return CreatedAtAction(nameof(GetQuestionById), new { id = result.Id }, result);
        }
    }
}
