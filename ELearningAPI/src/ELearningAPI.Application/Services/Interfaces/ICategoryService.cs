using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<CategoryDto>> GetBySlugAsync(string slug);
        Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync();
        Task<ApiResponse<Guid>> CreateAsync(CreateCategoryDto dto);
        Task<ApiResponse> UpdateAsync(Guid id, UpdateCategoryDto dto);
        Task<ApiResponse> DeleteAsync(Guid id);
        Task<ApiResponse<PagedResult<CategoryAdminDto>>> AdminGetSearchAsync(CategorySearchDto searchModel);
        Task<ApiResponse<CategoryAdminDto>> AdminGetByIdAsync(Guid id);
    }
}
