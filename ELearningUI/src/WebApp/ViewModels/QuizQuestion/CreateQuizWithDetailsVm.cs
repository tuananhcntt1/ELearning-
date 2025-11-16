
namespace WebApp.ViewModels.QuizQuestion
{
    public class CreateQuizWithDetailsVm
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int TimeLimit { get; set; } = 30;
        public int PassingScore { get; set; }
        public Guid SectionId { get; set; }
        public List<CreateQuizQuestionForQuizVm> QuizQuestions { get; set; } = new();
        public string? CourseSlug { get; set; } = null!;
    }
}

public class CreateQuizQuestionForQuizVm
{
    public string Question { get; set; } = null!;
    public int Points { get; set; } = 1;
    public List<CreateQuizAnswerForQuestionVm> QuizAnswers { get; set; } = new();
    public int CorrectAnswerIndex { get; set; }
}

public class CreateQuizAnswerForQuestionVm
{
    public string AnswerText { get; set; } = null!;
    public bool IsCorrect { get; set; }
}