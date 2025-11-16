namespace WebApp.DTOs.QuizAnswer
{
    public class UpdateQuizAnswerWithDetailsDto
    {
        public Guid? Id { get; set; }
        public string? AnswerText { get; set; }
        public bool? IsCorrect { get; set; }
    }
}
