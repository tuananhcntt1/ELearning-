namespace ELearningAPI.Application.DTOs.UserQuizAnswer
{
    public class UserQuizAnswerDto
    {
        public Guid Id { get; set; }
        public Guid UserQuizId { get; set; }
        public Guid QuizAnswerId { get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; }
    }
}