using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuizGame.API.Models
{
    [BsonIgnoreExtraElements]
    public class UserPerformance
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        [BsonElement("userId")]
        public string UserId { get; set; } = "default_user";
        
        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;
        
        [BsonElement("difficultyLevel")]
        public int DifficultyLevel { get; set; }
        
        [BsonElement("totalQuestions")]
        public int TotalQuestions { get; set; }
        
        [BsonElement("correctAnswers")]
        public int CorrectAnswers { get; set; }
        
        [BsonElement("score")]
        public double Score { get; set; }
        
        [BsonElement("completedAt")]
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
        
        [BsonElement("duration")]
        public string Duration { get; set; } = "0s";

        public double GetPercentage()
        {
            if (TotalQuestions == 0) return 0;
            return (CorrectAnswers * 100.0) / TotalQuestions;
        }

        public string GetDifficultyLabel()
        {
            return DifficultyLevel switch
            {
                1 => "Easy",
                2 => "Medium",
                3 => "Hard",
                _ => "Unknown"
            };
        }
    }
}
