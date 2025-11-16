using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IUserQuizService
    {
        Task<ApiResponse<UserQuizResultDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<UserQuizDto>>> GetAllAsync(
            Guid? quizId = null,
            Boolean? isCompleted = null,
            Boolean? isPassed = null,
            Boolean? latestAttempt = null
        );
        Task<ApiResponse<UserQuizStartDto>> StartQuizAsync(CreateUserQuizDto dto);
        Task<ApiResponse<UserQuizResultWithProgressDto>> SubmitQuizAsync(UserQuizSubmissionDto dto);
    }
}
