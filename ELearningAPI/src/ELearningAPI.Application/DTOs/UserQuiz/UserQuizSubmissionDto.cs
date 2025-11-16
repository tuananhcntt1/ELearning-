using ELearningAPI.Application.DTOs.UserQuizAnswer;

namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class UserQuizSubmissionDto
    {
        public Guid UserQuizId { get; set; }
        public int TimeSpentInSeconds { get; set; }
        public List<QuizAnswerSubmissionDto> Answers { get; set; } = new();
    }

    public class QuizAnswerSubmissionDto
    {
        public Guid QuestionId { get; set; }
        public Guid? SelectedAnswerId { get; set; }
    }
}
