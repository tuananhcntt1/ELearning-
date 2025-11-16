using ELearningAPI.Application.DTOs.QuizQuestion;

namespace ELearningAPI.Application.DTOs.Quiz
{
    public class QuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TimeLimit { get; set; }
        public int TotalQuestion { get; set; }
        public int TotalPoints { get; set; }
        public int PassingScore { get; set; }
        public Guid SectionId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }

        public List<QuizQuestionDto> QuizQuestions { get; set; } = new();
    }
}
