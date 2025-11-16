using System.ComponentModel.DataAnnotations;

namespace ELearningAPI.Application.DTOs.Quiz
{
    public class UpdateQuizDto
    {
        public Guid Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public int? TimeLimit { get; set; }

        public int? PassingScore { get; set; }
    }
}
