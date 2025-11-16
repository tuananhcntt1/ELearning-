namespace WebApp.ViewModels.UserQuiz
{
    public class UserQuizSubmissionVm
    {
        public string UserQuizId { get; set; }
        public int TimeSpentInSeconds { get; set; }
        public List<QuizAnswerSubmissionVm> Answers { get; set; }
    }

    public class QuizAnswerSubmissionVm
    {
        public Guid QuestionId { get; set; }
        public Guid SelectedAnswerId { get; set; }
    }
}
