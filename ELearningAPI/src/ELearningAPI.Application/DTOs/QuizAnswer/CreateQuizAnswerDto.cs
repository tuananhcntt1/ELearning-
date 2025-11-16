namespace ELearningAPI.Application.DTOs.QuizAnswer
{
    public class CreateQuizAnswerDto
    {
        public Guid QuestionId { get; set; }
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
