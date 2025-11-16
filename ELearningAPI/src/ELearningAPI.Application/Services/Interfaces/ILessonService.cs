using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ILessonService
    {
        Task<ApiResponse<LessonDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<LessonDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<LessonDto>>> GetBySectionIdAsync(Guid sectionId);
        Task<ApiResponse<LessonDto>> CreateAsync(CreateLessonDto dto);
        Task<ApiResponse<LessonDto>> UpdateAsync(Guid id, UpdateLessonDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
        Task<ApiResponse<int>> MarkLessonAsCompleted(Guid lessonId);
    }
}
