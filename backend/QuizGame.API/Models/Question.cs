using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuizGame.API.Models
{
    [BsonIgnoreExtraElements]
    public class Question
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        [BsonElement("text")]
        public string Text { get; set; } = string.Empty;
        
        [BsonElement("optionA")]
        public string OptionA { get; set; } = string.Empty;
        
        [BsonElement("optionB")]
        public string OptionB { get; set; } = string.Empty;
        
        [BsonElement("optionC")]
        public string OptionC { get; set; } = string.Empty;
        
        [BsonElement("optionD")]
        public string OptionD { get; set; } = string.Empty;
        
        [BsonElement("correctAnswer")]
        public string CorrectAnswer { get; set; } = string.Empty; // A, B, C, or D
        
        [BsonElement("category")]
        public string Category { get; set; } = "General";
        
        [BsonElement("difficultyLevel")]
        public int DifficultyLevel { get; set; } = 1; // 1-5
        
        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
