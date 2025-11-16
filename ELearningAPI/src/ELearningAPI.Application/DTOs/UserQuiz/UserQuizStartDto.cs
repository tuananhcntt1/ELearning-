using ELearningAPI.Application.DTOs.QuizQuestion;

namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class UserQuizStartDto
    {
        public Guid UserQuizId { get; set; }
        public Guid QuizId { get; set; }
        public DateTime StartedAt { get; set; }
    }
}
