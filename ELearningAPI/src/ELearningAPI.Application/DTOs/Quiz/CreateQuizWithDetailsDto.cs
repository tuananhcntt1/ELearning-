using ELearningAPI.Application.DTOs.QuizQuestion;

namespace ELearningAPI.Application.DTOs.Quiz
{
    public class CreateQuizWithDetailsDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int TimeLimit { get; set; } = 30;
        public int PassingScore { get; set; }
        public Guid SectionId { get; set; }
        public List<CreateQuizQuestionForQuizDto> QuizQuestions { get; set; } = new();
    }
}
