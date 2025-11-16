using System.ComponentModel.DataAnnotations;

namespace ELearningAPI.Application.DTOs.Quiz
{
    public class CreateQuizDto
    {
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int TimeLimit { get; set; } = 30;

        public int TotalQuestion { get; set; }

        public int PassingScore { get; set; }

        public Guid SectionId { get; set; }
    }
}
