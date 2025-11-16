namespace ELearningAPI.Application.DTOs.QuizAnswer
{
    public class QuizAnswerDto
    {
        public Guid Id { get; set; }
        public Guid QuestionId { get; set; }
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
