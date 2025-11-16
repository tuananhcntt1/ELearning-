using WebApp.DTOs.QuizAnswer;

namespace WebApp.DTOs.QuizQuestion
{
    public class UpdateQuizQuestionWithDetailsDto
    {
        public Guid? Id { get; set; }
        public string? Question { get; set; }
        public int? Points { get; set; }
        public List<UpdateQuizAnswerWithDetailsDto> QuizAnswers { get; set; } = new();
    }
}
