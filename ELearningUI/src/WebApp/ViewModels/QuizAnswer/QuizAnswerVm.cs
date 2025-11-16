namespace WebApp.ViewModels.QuizAnswer
{
    public class QuizAnswerVm
    {
        public Guid Id { get; set; }
        public Guid QuestionId { get; set; }
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
