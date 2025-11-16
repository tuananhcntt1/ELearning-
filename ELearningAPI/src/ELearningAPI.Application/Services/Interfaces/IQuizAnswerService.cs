using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IQuizAnswerService
    {
        Task<ApiResponse<QuizAnswerDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<QuizAnswerDto>>> GetAllAsync(Guid? questionId = null);
        Task<ApiResponse<QuizAnswerDto>> CreateAsync(CreateQuizAnswerDto dto);
        Task<ApiResponse<QuizAnswerDto>> UpdateAsync(Guid id, UpdateQuizAnswerDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
    }
}
