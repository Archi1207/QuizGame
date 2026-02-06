using MongoDB.Driver;
using QuizGame.API.Data;
using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public interface IQuizService
    {
        Task<List<Question>> GetAllQuestionsAsync();
        Task<List<Question>> GetQuestionsByCategoryAsync(string category);
        Task<List<Question>> GetQuestionsByDifficultyAsync(int difficulty);
        Task<List<Question>> GetQuestionsByCategoryAndDifficultyAsync(string category, int difficulty);
        Task<Question?> GetQuestionByIdAsync(string id);
        Task<Question> AddQuestionAsync(Question question);
        Task<QuizResult> SaveQuizResultAsync(QuizResult result);
        Task<List<QuizResult>> GetLeaderboardAsync(string? category = null);
        Task<QuizResult?> GetPlayerResultAsync(string playerName, string category);
    }

    public class QuizService : IQuizService
    {
        private readonly IMongoDbContext _mongoDbContext;
        private readonly ILogger<QuizService> _logger;

        public QuizService(IMongoDbContext mongoDbContext, ILogger<QuizService> logger)
        {
            _mongoDbContext = mongoDbContext;
            _logger = logger;
        }

        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            try
            {
                var questions = await _mongoDbContext.Questions.Find(_ => true).ToListAsync();
                _logger.LogInformation($"Retrieved {questions.Count} questions from MongoDB");
                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting all questions: {ex.Message}");
                // If MongoDB is temporarily unavailable, return an empty list
                // so the API does not crash. The frontend will show a friendly
                // "No questions found" message instead of a 500 error.
                return new List<Question>();
            }
        }

        public async Task<List<Question>> GetQuestionsByCategoryAsync(string category)
        {
            try
            {
                var filter = Builders<Question>.Filter.Eq(q => q.Category, category);
                var questions = await _mongoDbContext.Questions.Find(filter).ToListAsync();
                _logger.LogInformation($"Retrieved {questions.Count} questions from category: {category}");
                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting questions by category: {ex.Message}");
                return new List<Question>();
            }
        }

        public async Task<List<Question>> GetQuestionsByDifficultyAsync(int difficulty)
        {
            try
            {
                var filter = Builders<Question>.Filter.Eq(q => q.DifficultyLevel, difficulty);
                var questions = await _mongoDbContext.Questions.Find(filter).ToListAsync();
                _logger.LogInformation($"Retrieved {questions.Count} questions with difficulty: {difficulty}");
                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting questions by difficulty: {ex.Message}");
                return new List<Question>();
            }
        }

        public async Task<List<Question>> GetQuestionsByCategoryAndDifficultyAsync(string category, int difficulty)
        {
            try
            {
                var filter = Builders<Question>.Filter.And(
                    Builders<Question>.Filter.Eq(q => q.Category, category),
                    Builders<Question>.Filter.Eq(q => q.DifficultyLevel, difficulty)
                );
                var questions = await _mongoDbContext.Questions.Find(filter).ToListAsync();
                _logger.LogInformation($"Retrieved {questions.Count} questions from category: {category}, difficulty: {difficulty}");
                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting filtered questions: {ex.Message}");
                return new List<Question>();
            }
        }

        public async Task<Question?> GetQuestionByIdAsync(string id)
        {
            try
            {
                var filter = Builders<Question>.Filter.Eq(q => q.Id, id);
                var question = await _mongoDbContext.Questions.Find(filter).FirstOrDefaultAsync();
                return question;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting question by id: {ex.Message}");
                return null;
            }
        }

        public async Task<Question> AddQuestionAsync(Question question)
        {
            try
            {
                await _mongoDbContext.Questions.InsertOneAsync(question);
                _logger.LogInformation($"Added new question with ID: {question.Id}");
                return question;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding question: {ex.Message}");
                throw;
            }
        }

        public async Task<QuizResult> SaveQuizResultAsync(QuizResult result)
        {
            try
            {
                result.CompletedAt = DateTime.UtcNow;
                await _mongoDbContext.QuizResults.InsertOneAsync(result);
                _logger.LogInformation($"Saved quiz result for player: {result.PlayerName}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving quiz result: {ex.Message}");
                throw;
            }
        }

        public async Task<List<QuizResult>> GetLeaderboardAsync(string? category = null)
        {
            try
            {
                var filter = string.IsNullOrEmpty(category) 
                    ? FilterDefinition<QuizResult>.Empty 
                    : Builders<QuizResult>.Filter.Eq(r => r.Category, category);

                var leaderboard = await _mongoDbContext.QuizResults
                    .Find(filter)
                    .SortByDescending(r => r.Score)
                    .ThenBy(r => r.CompletedAt)
                    .ToListAsync();

                _logger.LogInformation($"Retrieved leaderboard with {leaderboard.Count} entries");
                return leaderboard;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting leaderboard: {ex.Message}");
                return new List<QuizResult>();
            }
        }

        public async Task<QuizResult?> GetPlayerResultAsync(string playerName, string category)
        {
            try
            {
                var filter = Builders<QuizResult>.Filter.And(
                    Builders<QuizResult>.Filter.Eq(r => r.PlayerName, playerName),
                    Builders<QuizResult>.Filter.Eq(r => r.Category, category)
                );

                var result = await _mongoDbContext.QuizResults.Find(filter).FirstOrDefaultAsync();
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting player result: {ex.Message}");
                return null;
            }
        }
    }
}
