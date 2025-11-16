using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ICourseService
    {
        Task<ApiResponse<CourseDto>> CreateAsync(CreateCourseDto dto);
        Task<ApiResponse<IEnumerable<CourseDto>>> GetAllAsync();
        Task<ApiResponse<CourseDetailDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<CourseDetailDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<CourseDto>> UpdateAsync(Guid id, UpdateCourseDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
        Task<ApiResponse<PagedResult<CourseDto>>> GetListCourseWithSearchModelAsync(CourseSearchDto searchModel);
        Task<ApiResponse> EnrollCourseAsync(Guid courseId);
        Task<ApiResponse<IEnumerable<CourseProgressDto>>> GetMyLearningProgressAsync(Guid userId, LearningProgressFilter filter);
        Task<ApiResponse<PagedResult<CourseAdminDto>>> AdminGetSearchAsync(CourseSearchDto searchModel);
    }
}
