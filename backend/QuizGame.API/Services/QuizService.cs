using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public interface IQuizService
    {
        Task<List<Question>> GetAllQuestionsAsync();
        Task<List<Question>> GetQuestionsByCategoryAsync(string category);
        Task<List<Question>> GetQuestionsByDifficultyAsync(int difficulty);
        Task<List<Question>> GetQuestionsByCategoryAndDifficultyAsync(string category, int difficulty);
        Task<Question?> GetQuestionByIdAsync(int id);
        Task<Question> AddQuestionAsync(Question question);
        Task<QuizResult> SaveQuizResultAsync(QuizResult result);
        Task<List<QuizResult>> GetLeaderboardAsync(string? category = null);
        Task<QuizResult?> GetPlayerResultAsync(string playerName, string category);
    }

    public class QuizService : IQuizService
    {
        private static List<Question> questions = QuestionsData.GenerateQuestions();

        private static List<QuizResult> results = new();

        public Task<List<Question>> GetAllQuestionsAsync()
        {
            return Task.FromResult(questions);
        }

        public Task<List<Question>> GetQuestionsByCategoryAsync(string category)
        {
            var filtered = questions.Where(q => q.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult(filtered);
        }

        public Task<List<Question>> GetQuestionsByDifficultyAsync(int difficulty)
        {
            var filtered = questions.Where(q => q.DifficultyLevel == difficulty).ToList();
            return Task.FromResult(filtered);
        }

        public Task<List<Question>> GetQuestionsByCategoryAndDifficultyAsync(string category, int difficulty)
        {
            var filtered = questions.Where(q => 
                q.Category.Equals(category, StringComparison.OrdinalIgnoreCase) && 
                q.DifficultyLevel == difficulty).ToList();
            return Task.FromResult(filtered);
        }

        public Task<Question?> GetQuestionByIdAsync(int id)
        {
            var question = questions.FirstOrDefault(q => q.Id == id);
            return Task.FromResult(question);
        }

        public Task<Question> AddQuestionAsync(Question question)
        {
            question.Id = questions.Count > 0 ? questions.Max(q => q.Id) + 1 : 1;
            questions.Add(question);
            return Task.FromResult(question);
        }

        public Task<QuizResult> SaveQuizResultAsync(QuizResult result)
        {
            result.Id = results.Count > 0 ? results.Max(r => r.Id) + 1 : 1;
            result.CompletedAt = DateTime.UtcNow;
            results.Add(result);
            return Task.FromResult(result);
        }

        public Task<List<QuizResult>> GetLeaderboardAsync(string? category = null)
        {
            var filtered = category == null ? results : results.Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            var leaderboard = filtered.OrderByDescending(r => r.Score).ThenBy(r => r.CompletedAt).ToList();
            return Task.FromResult(leaderboard);
        }

        public Task<QuizResult?> GetPlayerResultAsync(string playerName, string category)
        {
            var result = results.FirstOrDefault(r => r.PlayerName.Equals(playerName, StringComparison.OrdinalIgnoreCase) && r.Category == category);
            return Task.FromResult(result);
        }
    }
}
