using MongoDB.Driver;
using QuizGame.API.Data;
using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public interface IPerformanceService
    {
        Task<UserPerformance> RecordPerformanceAsync(UserPerformance performance);
        Task<List<UserPerformance>> GetUserPerformanceAsync(string userId);
        Task<List<UserPerformance>> GetRecentPerformanceAsync(string userId, int days = 30);
        Task<UserPerformance?> GetBestPerformanceAsync(string userId);
        Task<double> GetAverageScoreAsync(string userId);
    }

    public class PerformanceService : IPerformanceService
    {
        private readonly IMongoDbContext _mongoDbContext;
        private readonly ILogger<PerformanceService> _logger;

        public PerformanceService(IMongoDbContext mongoDbContext, ILogger<PerformanceService> logger)
        {
            _mongoDbContext = mongoDbContext;
            _logger = logger;
        }

        public async Task<UserPerformance> RecordPerformanceAsync(UserPerformance performance)
        {
            try
            {
                performance.CompletedAt = DateTime.UtcNow;
                await _mongoDbContext.UserPerformances.InsertOneAsync(performance);
                _logger.LogInformation($"Recorded performance for user: {performance.UserId}");
                return performance;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error recording performance: {ex.Message}");
                throw;
            }
        }

        public async Task<List<UserPerformance>> GetUserPerformanceAsync(string userId)
        {
            try
            {
                var filter = Builders<UserPerformance>.Filter.Eq(p => p.UserId, userId);
                return await _mongoDbContext.UserPerformances
                    .Find(filter)
                    .SortByDescending(p => p.CompletedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user performance: {ex.Message}");
                return new List<UserPerformance>();
            }
        }

        public async Task<List<UserPerformance>> GetRecentPerformanceAsync(string userId, int days = 30)
        {
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-days);
                var filter = Builders<UserPerformance>.Filter.And(
                    Builders<UserPerformance>.Filter.Eq(p => p.UserId, userId),
                    Builders<UserPerformance>.Filter.Gte(p => p.CompletedAt, cutoffDate)
                );
                return await _mongoDbContext.UserPerformances
                    .Find(filter)
                    .SortByDescending(p => p.CompletedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting recent performance: {ex.Message}");
                return new List<UserPerformance>();
            }
        }

        public async Task<UserPerformance?> GetBestPerformanceAsync(string userId)
        {
            try
            {
                var filter = Builders<UserPerformance>.Filter.Eq(p => p.UserId, userId);
                return await _mongoDbContext.UserPerformances
                    .Find(filter)
                    .SortByDescending(p => p.Score)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting best performance: {ex.Message}");
                return null;
            }
        }

        public async Task<double> GetAverageScoreAsync(string userId)
        {
            try
            {
                var filter = Builders<UserPerformance>.Filter.Eq(p => p.UserId, userId);
                var performances = await _mongoDbContext.UserPerformances
                    .Find(filter)
                    .ToListAsync();
                
                if (performances.Count == 0) return 0.0;
                
                return performances.Average(p => p.Score);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting average score: {ex.Message}");
                return 0.0;
            }
        }
    }
}
