namespace QuizGame.API.Models
{
    public class QuizResult
    {
        public int Id { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime CompletedAt { get; set; }
        public string Category { get; set; } = "General";
    }
}
