using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public interface IPerformanceService
    {
        Task<UserPerformance> RecordPerformanceAsync(UserPerformance performance);
        Task<List<UserPerformance>> GetUserPerformanceAsync(string userId);
        Task<List<UserPerformance>> GetRecentPerformanceAsync(string userId, int days = 30);
        Task<UserPerformance> GetBestPerformanceAsync(string userId);
        Task<double> GetAverageScoreAsync(string userId);
    }

    public class PerformanceService : IPerformanceService
    {
        // In-memory storage for demo (replace with database in production)
        private static readonly List<UserPerformance> _performances = new();

        public Task<UserPerformance> RecordPerformanceAsync(UserPerformance performance)
        {
            performance.Id = _performances.Count + 1;
            performance.CompletedAt = DateTime.UtcNow;
            _performances.Add(performance);
            return Task.FromResult(performance);
        }

        public Task<List<UserPerformance>> GetUserPerformanceAsync(string userId)
        {
            var userPerformances = _performances
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CompletedAt)
                .ToList();
            return Task.FromResult(userPerformances);
        }

        public Task<List<UserPerformance>> GetRecentPerformanceAsync(string userId, int days = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var recentPerformances = _performances
                .Where(p => p.UserId == userId && p.CompletedAt >= cutoffDate)
                .OrderByDescending(p => p.CompletedAt)
                .ToList();
            return Task.FromResult(recentPerformances);
        }

        public Task<UserPerformance?> GetBestPerformanceAsync(string userId)
        {
            var bestPerformance = _performances
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Score)
                .FirstOrDefault();
            return Task.FromResult(bestPerformance);
        }

        public Task<double> GetAverageScoreAsync(string userId)
        {
            var userPerformances = _performances.Where(p => p.UserId == userId).ToList();
            if (userPerformances.Count == 0) return Task.FromResult(0.0);
            
            var averageScore = userPerformances.Average(p => p.Score);
            return Task.FromResult(averageScore);
        }
    }
}
