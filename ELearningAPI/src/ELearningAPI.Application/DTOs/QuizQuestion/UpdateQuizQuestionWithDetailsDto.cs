using ELearningAPI.Application.DTOs.QuizAnswer;

namespace ELearningAPI.Application.DTOs.QuizQuestion
{
    public class UpdateQuizQuestionWithDetailsDto
    {
        public string? Id { get; set; }
        public string? Question { get; set; }
        public int? Points { get; set; }
        public List<UpdateQuizAnswerWithDetailsDto> QuizAnswers { get; set; } = new();
    }
}
