namespace QuizGame.API.Models
{
    public class UserRegistrationRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
