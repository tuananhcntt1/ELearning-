using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IQuizService
    {
        Task<ApiResponse<QuizDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<QuizDto>> GetByIdWithDetailsAsync(Guid id);
        Task<ApiResponse<IEnumerable<QuizDto>>> GetAllAsync(Guid? courseId = null);
        Task<ApiResponse<IEnumerable<QuizDto>>> GetAllWithDetailsAsync(Guid? courseId = null);
        Task<ApiResponse<QuizDto>> CreateAsync(CreateQuizDto dto);
        Task<ApiResponse<QuizDto>> CreateWithDetailsAsync(CreateQuizWithDetailsDto dto);
        Task<ApiResponse<QuizDto>> UpdateAsync(Guid id, UpdateQuizDto dto);
        Task<ApiResponse<QuizDto>> UpdateWithDetailsAsync(Guid id, UpdateQuizWithDetailsDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
    }
}
