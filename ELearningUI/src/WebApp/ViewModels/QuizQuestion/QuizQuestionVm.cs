
using WebApp.ViewModels.QuizAnswer;

namespace WebApp.ViewModels.QuizQuestion
{
    public class QuizQuestionVm
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public string Question { get; set; } = null!;
        public int Points { get; set; }
        public List<QuizAnswerVm> QuizAnswers { get; set; } = new();
    }
}
