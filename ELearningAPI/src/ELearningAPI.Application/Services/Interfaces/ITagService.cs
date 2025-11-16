using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ITagService
    {
        Task<ApiResponse<TagDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<TagDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<IEnumerable<TagDto>>> GetAllAsync();
        Task<ApiResponse<PagedResult<TagAdminDto>>> AdminGetSearchAsync(TagSearchDto searchModel);
        Task<ApiResponse<Guid>> CreateAsync(CreateTagDto dto);
        Task<ApiResponse> UpdateAsync(Guid id, UpdateTagDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
    }
}
