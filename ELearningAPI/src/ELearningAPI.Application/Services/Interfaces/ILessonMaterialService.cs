using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ILessonMaterialService
    {
        Task<ApiResponse<LessonMaterialDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<LessonMaterialDto>>> GetAllAsync();
        Task<ApiResponse<LessonMaterialDto>> CreateAsync(CreateLessonMaterialDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
        Task<ApiResponse<IEnumerable<LessonMaterialDto>>> GetByLessonIdAsync(Guid lessonId);
    }
}
