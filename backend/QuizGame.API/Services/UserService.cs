using MongoDB.Driver;
using QuizGame.API.Data;
using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public interface IUserService
    {
        Task<User?> GetOrCreateUserAsync(string userId, string userName, string? email = null);
        Task<User?> GetUserAsync(string userId);
        Task<List<User>> GetAllUsersAsync();
        Task UpdateLastActivityAsync(string userId);
        Task DeleteUserAsync(string userId);
    }

    public class UserService : IUserService
    {
        private readonly IMongoDbContext _mongoDbContext;
        private readonly ILogger<UserService> _logger;

        public UserService(IMongoDbContext mongoDbContext, ILogger<UserService> logger)
        {
            _mongoDbContext = mongoDbContext;
            _logger = logger;
        }

        public async Task<User?> GetOrCreateUserAsync(string userId, string userName, string? email = null)
        {
            try
            {
                var filter = Builders<User>.Filter.Eq(u => u.UserId, userId);
                var user = await _mongoDbContext.Users.Find(filter).FirstOrDefaultAsync();
                
                if (user == null)
                {
                    user = new User
                    {
                        UserId = userId,
                        UserName = userName,
                        Email = email,
                        CreatedAt = DateTime.UtcNow,
                        LastActivityAt = DateTime.UtcNow,
                        IsActive = true
                    };
                    
                    await _mongoDbContext.Users.InsertOneAsync(user);
                    _logger.LogInformation($"Created new user: {userId}");
                }
                else
                {
                    var update = Builders<User>.Update.Set(u => u.LastActivityAt, DateTime.UtcNow);
                    await _mongoDbContext.Users.UpdateOneAsync(filter, update);
                }
                
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating/getting user: {ex.Message}");
                return null;
            }
        }

        public async Task<User?> GetUserAsync(string userId)
        {
            try
            {
                var filter = Builders<User>.Filter.Eq(u => u.UserId, userId);
                return await _mongoDbContext.Users.Find(filter).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting user: {ex.Message}");
                return null;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                return await _mongoDbContext.Users.Find(_ => true).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting all users: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task UpdateLastActivityAsync(string userId)
        {
            try
            {
                var filter = Builders<User>.Filter.Eq(u => u.UserId, userId);
                var update = Builders<User>.Update.Set(u => u.LastActivityAt, DateTime.UtcNow);
                await _mongoDbContext.Users.UpdateOneAsync(filter, update);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating user activity: {ex.Message}");
            }
        }

        public async Task DeleteUserAsync(string userId)
        {
            try
            {
                var filter = Builders<User>.Filter.Eq(u => u.UserId, userId);
                await _mongoDbContext.Users.DeleteOneAsync(filter);
                _logger.LogInformation($"Deleted user: {userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting user: {ex.Message}");
            }
        }
    }
}
