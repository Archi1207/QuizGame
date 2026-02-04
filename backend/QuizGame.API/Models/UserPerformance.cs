namespace QuizGame.API.Models
{
    public class UserPerformance
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "default_user";
        public string Category { get; set; } = string.Empty;
        public int DifficultyLevel { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double Score { get; set; }
        public DateTime CompletedAt { get; set; }
        public TimeSpan Duration { get; set; }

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
