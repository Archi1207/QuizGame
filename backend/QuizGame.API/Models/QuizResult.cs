using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuizGame.API.Models
{
    [BsonIgnoreExtraElements]
    public class QuizResult
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        [BsonElement("playerName")]
        public string PlayerName { get; set; } = string.Empty;
        
        [BsonElement("score")]
        public int Score { get; set; }
        
        [BsonElement("totalQuestions")]
        public int TotalQuestions { get; set; }
        
        [BsonElement("completedAt")]
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
        
        [BsonElement("category")]
        public string Category { get; set; } = "General";
    }
}
