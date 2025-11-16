namespace ELearningAPI.Application.DTOs.UserQuizAnswer
{
    public class UpdateUserQuizAnswerDto
    {
        public Guid Id { get; set; }
        public Guid? UserQuizId { get; set; }
        public Guid? QuizAnswerId { get; set; }
        public bool? IsCorrect { get; set; }
    }
}
