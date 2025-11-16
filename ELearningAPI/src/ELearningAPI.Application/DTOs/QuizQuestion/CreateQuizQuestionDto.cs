namespace ELearningAPI.Application.DTOs.QuizQuestion
{
    public class CreateQuizQuestionDto
    {
        public Guid QuizId { get; set; }
        public string Question { get; set; }
        public int Points { get; set; }
    }
}
