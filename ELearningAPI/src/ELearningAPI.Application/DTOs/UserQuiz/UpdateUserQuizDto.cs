namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class UpdateUserQuizDto
    {
        public Guid Id { get; set; }
        public int? Score { get; set; }
        public int? CorrectAnswers { get; set; }
        public bool? IsPassed { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? TimeSpentInSeconds { get; set; }
    }
}
