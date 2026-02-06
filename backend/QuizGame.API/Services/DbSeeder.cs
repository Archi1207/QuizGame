using MongoDB.Driver;
using QuizGame.API.Data;
using QuizGame.API.Models;

namespace QuizGame.API.Services
{
    public class DbSeeder
    {
        private readonly IMongoDbContext _mongoDbContext;
        private readonly ILogger<DbSeeder> _logger;

        public DbSeeder(IMongoDbContext mongoDbContext, ILogger<DbSeeder> logger)
        {
            _mongoDbContext = mongoDbContext;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Seed Questions
                var questionsCount = await _mongoDbContext.Questions.EstimatedDocumentCountAsync();
                if (questionsCount == 0)
                {
                    var questions = GenerateSampleQuestions();
                    await _mongoDbContext.Questions.InsertManyAsync(questions);
                    _logger.LogInformation($"✅ Seeded {questions.Count} questions");
                }
                else
                {
                    _logger.LogInformation($"✅ Questions already exist: {questionsCount} total");
                }

                // Seed Sample Users
                var usersCount = await _mongoDbContext.Users.EstimatedDocumentCountAsync();
                if (usersCount == 0)
                {
                    var users = new List<User>
                    {
                        new User 
                        { 
                            UserId = "user_001", 
                            UserName = "John Doe", 
                            Email = "john@example.com",
                            CreatedAt = DateTime.UtcNow,
                            LastActivityAt = DateTime.UtcNow,
                            IsActive = true
                        },
                        new User 
                        { 
                            UserId = "user_002", 
                            UserName = "Jane Smith", 
                            Email = "jane@example.com",
                            CreatedAt = DateTime.UtcNow,
                            LastActivityAt = DateTime.UtcNow,
                            IsActive = true
                        },
                        new User 
                        { 
                            UserId = "user_003", 
                            UserName = "Bob Johnson", 
                            Email = "bob@example.com",
                            CreatedAt = DateTime.UtcNow,
                            LastActivityAt = DateTime.UtcNow,
                            IsActive = true
                        }
                    };
                    await _mongoDbContext.Users.InsertManyAsync(users);
                    _logger.LogInformation($"✅ Seeded {users.Count} users");
                }
                else
                {
                    _logger.LogInformation($"✅ Users already exist: {usersCount} total");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Seeding error: {ex.Message}");
            }
        }

        private List<Question> GenerateSampleQuestions()
        {
            return new List<Question>
            {
                // Science - Easy
                new Question
                {
                    Text = "What is the chemical symbol for gold?",
                    OptionA = "Go", OptionB = "Au", OptionC = "Gd", OptionD = "Ag",
                    CorrectAnswer = "B", Category = "Science", DifficultyLevel = 1
                },
                new Question
                {
                    Text = "How many bones are in the human body?",
                    OptionA = "186", OptionB = "206", OptionC = "286", OptionD = "106",
                    CorrectAnswer = "B", Category = "Science", DifficultyLevel = 1
                },
                new Question
                {
                    Text = "What is the speed of light?",
                    OptionA = "3 × 10^8 m/s", OptionB = "3 × 10^7 m/s", OptionC = "3 × 10^9 m/s", OptionD = "3 × 10^6 m/s",
                    CorrectAnswer = "A", Category = "Science", DifficultyLevel = 1
                },

                // Geography - Easy
                new Question
                {
                    Text = "What is the capital of France?",
                    OptionA = "Lyon", OptionB = "Marseille", OptionC = "Paris", OptionD = "Nice",
                    CorrectAnswer = "C", Category = "Geography", DifficultyLevel = 1
                },
                new Question
                {
                    Text = "Which is the largest continent?",
                    OptionA = "Africa", OptionB = "Europe", OptionC = "Asia", OptionD = "Australia",
                    CorrectAnswer = "C", Category = "Geography", DifficultyLevel = 1
                },

                // History - Easy
                new Question
                {
                    Text = "In what year did the Titanic sink?",
                    OptionA = "1912", OptionB = "1915", OptionC = "1920", OptionD = "1905",
                    CorrectAnswer = "A", Category = "History", DifficultyLevel = 1
                },

                // Science - Medium
                new Question
                {
                    Text = "What is the powerhouse of the cell?",
                    OptionA = "Nucleus", OptionB = "Mitochondria", OptionC = "Ribosome", OptionD = "Golgi",
                    CorrectAnswer = "B", Category = "Science", DifficultyLevel = 2
                },
                new Question
                {
                    Text = "What is the process by which plants make food?",
                    OptionA = "Respiration", OptionB = "Photosynthesis", OptionC = "Fermentation", OptionD = "Digestion",
                    CorrectAnswer = "B", Category = "Science", DifficultyLevel = 2
                },

                // Geography - Medium
                new Question
                {
                    Text = "What is the longest river in the world?",
                    OptionA = "Amazon", OptionB = "Nile", OptionC = "Yangtze", OptionD = "Mississippi",
                    CorrectAnswer = "B", Category = "Geography", DifficultyLevel = 2
                },

                // Mathematics - Medium
                new Question
                {
                    Text = "What is the square root of 144?",
                    OptionA = "10", OptionB = "11", OptionC = "12", OptionD = "13",
                    CorrectAnswer = "C", Category = "Mathematics", DifficultyLevel = 2
                },

                // Science - Hard
                new Question
                {
                    Text = "What is the Heisenberg Uncertainty Principle?",
                    OptionA = "Position and momentum cannot be simultaneously determined",
                    OptionB = "Energy cannot be created or destroyed",
                    OptionC = "Every action has an equal reaction",
                    OptionD = "Entropy always increases",
                    CorrectAnswer = "A", Category = "Science", DifficultyLevel = 3
                },

                // History - Hard
                new Question
                {
                    Text = "In what year did the Berlin Wall fall?",
                    OptionA = "1987", OptionB = "1989", OptionC = "1991", OptionD = "1988",
                    CorrectAnswer = "B", Category = "History", DifficultyLevel = 3
                },

                // Geography - Hard
                new Question
                {
                    Text = "What is the capital of Uzbekistan?",
                    OptionA = "Samarkand", OptionB = "Bukhara", OptionC = "Tashkent", OptionD = "Fergana",
                    CorrectAnswer = "C", Category = "Geography", DifficultyLevel = 3
                },

                // Mathematics - Hard
                new Question
                {
                    Text = "What is the limit of (sin x)/x as x approaches 0?",
                    OptionA = "0", OptionB = "1", OptionC = "undefined", OptionD = "infinity",
                    CorrectAnswer = "B", Category = "Mathematics", DifficultyLevel = 3
                },

                // Literature - Medium
                new Question
                {
                    Text = "Who wrote 'Pride and Prejudice'?",
                    OptionA = "Charlotte Brontë", OptionB = "Jane Austen", OptionC = "Emily Dickinson", OptionD = "Louisa May Alcott",
                    CorrectAnswer = "B", Category = "Literature", DifficultyLevel = 2
                },

                // Art - Easy
                new Question
                {
                    Text = "Who painted the Mona Lisa?",
                    OptionA = "Vincent Van Gogh", OptionB = "Pablo Picasso", OptionC = "Leonardo da Vinci", OptionD = "Michelangelo",
                    CorrectAnswer = "C", Category = "Art", DifficultyLevel = 1
                }
            };
        }
    }
}
