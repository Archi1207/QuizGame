using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuizGame.API.Models
{
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        
        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;
        
        [BsonElement("userName")]
        public string UserName { get; set; } = string.Empty;
        
        [BsonElement("email")]
        public string? Email { get; set; }
        
        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [BsonElement("lastActivityAt")]
        public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
        
        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;
    }
}
