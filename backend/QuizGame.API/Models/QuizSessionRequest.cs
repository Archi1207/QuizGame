namespace QuizGame.API.Models
{
    public class QuizSessionRequest
    {
        public string PlayerName { get; set; } = string.Empty;
        public string Category { get; set; } = "General";
        public int DifficultyLevel { get; set; } = 1;
        public int QuestionCount { get; set; } = 10;
    }
}
