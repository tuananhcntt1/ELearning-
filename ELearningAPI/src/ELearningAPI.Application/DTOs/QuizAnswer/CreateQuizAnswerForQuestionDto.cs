namespace ELearningAPI.Application.DTOs.QuizAnswer
{
    public class CreateQuizAnswerForQuestionDto
    {
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }
    }
}
