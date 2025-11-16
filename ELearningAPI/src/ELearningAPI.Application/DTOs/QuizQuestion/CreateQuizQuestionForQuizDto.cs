using ELearningAPI.Application.DTOs.QuizAnswer;

namespace ELearningAPI.Application.DTOs.QuizQuestion
{
    public class CreateQuizQuestionForQuizDto
    {
        public string Question { get; set; } = null!;
        public int Points { get; set; } = 1;
        public List<CreateQuizAnswerForQuestionDto> QuizAnswers { get; set; } = new();
    }
}
