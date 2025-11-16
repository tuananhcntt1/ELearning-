namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class QuizAnswerResultDto
    {
        public Guid AnswerId { get; set; }
        public Guid QuestionId { get; set; }
        public required string AnswerText { get; set; }
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
