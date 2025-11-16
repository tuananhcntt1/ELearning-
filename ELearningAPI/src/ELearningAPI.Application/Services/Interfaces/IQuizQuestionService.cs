using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IQuizQuestionService
    {
        Task<ApiResponse<QuizQuestionDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<QuizQuestionDto>> GetByIdWithDetailsAsync(Guid id);
        Task<ApiResponse<IEnumerable<QuizQuestionDto>>> GetAllAsync(Guid? quizId = null);
        Task<ApiResponse<IEnumerable<QuizQuestionDto>>> GetAllWithDetailsAsync(Guid? quizId = null);
        Task<ApiResponse<QuizQuestionDto>> CreateAsync(CreateQuizQuestionDto dto);
        Task<ApiResponse<QuizQuestionDto>> UpdateAsync(Guid id, UpdateQuizQuestionDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
    }
}
