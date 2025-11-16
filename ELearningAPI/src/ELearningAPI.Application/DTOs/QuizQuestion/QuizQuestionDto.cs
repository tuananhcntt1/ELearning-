using ELearningAPI.Application.DTOs.QuizAnswer;

namespace ELearningAPI.Application.DTOs.QuizQuestion
{
    public class QuizQuestionDto
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public string Question { get; set; } = null!;
        public int Points { get; set; }
        public List<QuizAnswerDto> QuizAnswers { get; set; } = new();
    }
}
