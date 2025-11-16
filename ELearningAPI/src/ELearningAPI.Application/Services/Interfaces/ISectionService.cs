using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ISectionService
    {
        Task<ApiResponse<SectionDto>> CreateAsync(CreateSectionDto dto);
        Task<ApiResponse<SectionDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<SectionDto>>> GetByCourseIdAsync(Guid courseId);
        Task<ApiResponse<SectionDto>> UpdateAsync(Guid id, UpdateSectionDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
    }
}
