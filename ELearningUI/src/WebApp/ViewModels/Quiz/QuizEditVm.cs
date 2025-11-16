using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.Quiz
{
    public class QuizEditVm
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        [Range(1, 300)]
        public int TimeLimit { get; set; } = 30;
        [Required]
        public int PassingScore { get; set; }
        [Required]
        public Guid SectionId { get; set; }
        [Required]
        public string CourseSlug { get; set; } = null!;
        [MinLength(1, ErrorMessage = "At least one question is required.")]
        public List<QuizEditQuestionVm> QuizQuestions { get; set; } = new();
    }

    public class QuizEditQuestionVm
    {
        public Guid? Id { get; set; }
        [Required]
        public string Question { get; set; } = null!;
        [Required]
        [Range(1, int.MaxValue)]
        public int Points { get; set; } = 1;
        [MinLength(4), MaxLength(4)]
        public List<QuizEditAnswerVm> QuizAnswers { get; set; } = new();
        public int CorrectAnswerIndex { get; set; }
    }

    public class QuizEditAnswerVm
    {
        public Guid? Id { get; set; }
        [Required]
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}