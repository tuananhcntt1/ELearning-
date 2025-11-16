using WebApp.DTOs.QuizQuestion;

namespace WebApp.DTOs.Quiz
{
    public class UpdateQuizWithDetailsDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? TimeLimit { get; set; }
        public int? PassingScore { get; set; }
        public List<UpdateQuizQuestionWithDetailsDto> QuizQuestions { get; set; } = new();
    }
}
