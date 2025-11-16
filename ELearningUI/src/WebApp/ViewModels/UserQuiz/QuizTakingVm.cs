using WebApp.ViewModels.Quiz;

namespace WebApp.ViewModels.UserQuiz
{
    public class QuizTakingVm
    {
        public Guid QuizId { get; set; }
        public Guid UserQuizId { get; set; }
        public int TimeLimitMinute { get; set; } = 0; 
    }
}
