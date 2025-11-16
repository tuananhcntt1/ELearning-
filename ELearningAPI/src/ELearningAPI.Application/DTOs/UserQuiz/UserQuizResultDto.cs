namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class UserQuizResultDto
    {
        public Guid UserQuizId { get; set; }
        public Guid UserId { get; set; }
        public Guid QuizId { get; set; }
        public int Score { get; set; }
        public int CorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public bool IsPassed { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
        public int TimeSpentInSeconds { get; set; }
        public List<QuizQuestionResultDto> QuizQuestionResults { get; set; } = new();
    }

    public class UserQuizResultWithProgressDto : UserQuizResultDto
    {
        public int LearningProgress { get; set; } = 0;
    }
}
