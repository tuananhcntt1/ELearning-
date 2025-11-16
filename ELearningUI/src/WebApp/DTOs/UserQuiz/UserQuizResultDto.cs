namespace WebApp.DTOs.UserQuiz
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
        public int LearningProgress { get; set; } = 0;
    }

    public class QuizQuestionResultDto
    {
        public Guid QuestionId { get; set; }
        public Guid QuizId { get; set; }
        public required string Question { get; set; }
        public int Points { get; set; }
        public List<QuizAnswerResultDto> QuizAnswers { get; set; } = new();
    }

    public class QuizAnswerResultDto
    {
        public Guid AnswerId { get; set; }
        public Guid QuestionId { get; set; }
        public required string AnswerText { get; set; }
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }
    }
}
