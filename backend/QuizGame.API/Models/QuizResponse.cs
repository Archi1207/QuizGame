namespace QuizGame.API.Models
{
    public class QuizResponse
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string PlayerAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
