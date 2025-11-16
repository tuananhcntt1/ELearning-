namespace ELearningAPI.Application.DTOs.QuizAnswer
{
    public class UpdateQuizAnswerDto
    {
        public Guid Id { get; set; }

        public Guid? QuestionId { get; set; }
        public string? AnswerText { get; set; }
        public bool? IsCorrect { get; set; }
    }
}
