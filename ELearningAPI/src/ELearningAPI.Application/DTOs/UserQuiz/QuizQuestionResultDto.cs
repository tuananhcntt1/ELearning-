namespace ELearningAPI.Application.DTOs.UserQuiz
{
    public class QuizQuestionResultDto
    {
        public Guid QuestionId { get; set; }
        public Guid QuizId { get; set; }
        public required string Question { get; set; }
        public int Points { get; set; }
        public bool IsCorrect { get; set; }
        public int EarnedPoints { get; set; }
        public List<QuizAnswerResultDto> QuizAnswers { get; set; } = new();
    }
}
