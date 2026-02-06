using MongoDB.Driver;
using Microsoft.Extensions.Options;
using QuizGame.API.Models;

namespace QuizGame.API.Data
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
    }

    public interface IMongoDbContext
    {
        IMongoCollection<Question> Questions { get; }
        IMongoCollection<QuizResult> QuizResults { get; }
        IMongoCollection<UserPerformance> UserPerformances { get; }
        IMongoCollection<User> Users { get; }
    }

    public class MongoDbContext : IMongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
            
            // Initialize collections
            InitializeCollections();
        }

        public IMongoCollection<Question> Questions => _database.GetCollection<Question>("questions");
        public IMongoCollection<QuizResult> QuizResults => _database.GetCollection<QuizResult>("quiz_results");
        public IMongoCollection<UserPerformance> UserPerformances => _database.GetCollection<UserPerformance>("user_performances");
        public IMongoCollection<User> Users => _database.GetCollection<User>("users");

        private void InitializeCollections()
        {
            try
            {
                // Create indexes for better query performance
                var questionsCollection = Questions;
                var categoryIndexModel = new CreateIndexModel<Question>(
                    Builders<Question>.IndexKeys.Ascending(q => q.Category)
                );
                questionsCollection.Indexes.CreateOne(categoryIndexModel);

                var difficultyIndexModel = new CreateIndexModel<Question>(
                    Builders<Question>.IndexKeys.Ascending(q => q.DifficultyLevel)
                );
                questionsCollection.Indexes.CreateOne(difficultyIndexModel);

                // Performance indexes
                var performanceCollection = UserPerformances;
                var userIdIndexModel = new CreateIndexModel<UserPerformance>(
                    Builders<UserPerformance>.IndexKeys.Ascending(p => p.UserId)
                );
                performanceCollection.Indexes.CreateOne(userIdIndexModel);

                var userIdScoreIndexModel = new CreateIndexModel<UserPerformance>(
                    Builders<UserPerformance>.IndexKeys.Ascending(p => p.UserId).Descending(p => p.Score)
                );
                performanceCollection.Indexes.CreateOne(userIdScoreIndexModel);

                // Leaderboard index
                var leaderboardIndexModel = new CreateIndexModel<QuizResult>(
                    Builders<QuizResult>.IndexKeys.Ascending(r => r.Category).Descending(r => r.Score)
                );
                QuizResults.Indexes.CreateOne(leaderboardIndexModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating indexes: {ex.Message}");
            }
        }
    }
}
