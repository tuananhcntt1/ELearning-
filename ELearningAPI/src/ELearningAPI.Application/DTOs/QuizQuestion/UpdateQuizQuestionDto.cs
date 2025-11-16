namespace ELearningAPI.Application.DTOs.QuizQuestion
{
    public class UpdateQuizQuestionDto
    {
        public Guid Id { get; set; }

        public Guid? QuizId { get; set; }
        public string Question { get; set; }
        public int? Points { get; set; }
    }
}
