namespace ELearningAPI.Application.DTOs.UserQuizAnswer
{
    public class CreateUserQuizAnswerDto
    {
        public Guid UserQuizId { get; set; }
        public Guid QuizAnswerId { get; set; }
    }
}
