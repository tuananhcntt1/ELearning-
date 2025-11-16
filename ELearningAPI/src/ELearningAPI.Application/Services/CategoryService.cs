using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ELearningAPI.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ICurrentUserService currentUserService,
            ILogger<CategoryService> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        #region User

        public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllAsync()
        {
            var categories = await _cacheService.GetOrSetAsync<IEnumerable<CategoryDto>>(
                CacheKeys.AllCategories,
                async _ =>
                {
                    var categories = await _unitOfWork
                        .GetRepository<Category, Guid>()
                        .GetQueryAsync();
                    return _mapper.Map<IEnumerable<CategoryDto>>(categories);
                },
                tags: [CacheTags.Category]
            );

            return ApiResponse<IEnumerable<CategoryDto>>.SuccessResponse(categories);
        }

        public async Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id)
        {
            var category = await _cacheService.GetOrSetAsync<CategoryDto>(
                CacheKeys.CategoryById(id),
                async _ =>
                {
                    var category =
                        await _unitOfWork.GetRepository<Category, Guid>().GetByIdAsync(id)
                        ?? throw new NotFoundException("Category not found.");
                    var categoryDto = _mapper.Map<CategoryDto>(category);
                    return categoryDto;
                },
                tags: [CacheTags.Category]
            );

            return ApiResponse<CategoryDto>.SuccessResponse(category);
        }

        // Add this new method after GetByIdAsync
        public async Task<ApiResponse<CategoryDto>> GetBySlugAsync(string slug)
        {
            var category = await _cacheService.GetOrSetAsync<CategoryDto>(
                CacheKeys.CategoryBySlug(slug),
                async _ =>
                {
                    var category =
                        await _unitOfWork
                            .GetRepository<Category, Guid>()
                            .GetOneAsync(c => c.Slug == slug)
                        ?? throw new NotFoundException($"Category with slug '{slug}' not found.");
                    var categoryDto = _mapper.Map<CategoryDto>(category);
                    return categoryDto;
                },
                tags: [CacheTags.Category]
            );

            return ApiResponse<CategoryDto>.SuccessResponse(category);
        }

        #endregion

        #region Admin
        public async Task<ApiResponse<CategoryAdminDto>> AdminGetByIdAsync(Guid id)
        {
            var category = await _cacheService.GetOrSetAsync<CategoryAdminDto>(
                CacheKeys.CategoryById(id).WithRole(Domain.Enums.UserRole.Admin),
                async _ =>
                {
                    var category =
                        await _unitOfWork.GetRepository<Category, Guid>().GetByIdAsync(id)
                        ?? throw new NotFoundException("Category not found.");
                    var userIds = new List<Guid>();

                    userIds.Add(category.CreatedBy);
                    userIds.Add(category.LastModifiedBy);

                    var users = (await _unitOfWork.GetRepository<DomainUser, Guid>().GetQueryAsync())
                        .Where(u => userIds.Contains(u.Id))
                        .ToList();
                    var dto = _mapper.Map<CategoryAdminDto>(category);
                    dto.CreatedByName = users.FirstOrDefault(u => u.Id == category.CreatedBy)?.FullName ?? string.Empty;
                    dto.LastModifiedByName = category.LastModifiedBy != Guid.Empty
                        ? users.FirstOrDefault(u => u.Id == category.LastModifiedBy)?.FullName
                        : string.Empty;
                    return dto;
                },
                tags: [CacheTags.Category]
            );

            return ApiResponse<CategoryAdminDto>.SuccessResponse(category);
        }

        public async Task<ApiResponse<Guid>> CreateAsync(CreateCategoryDto dto)
        {
            var slug = SlugifyHelper.GenerateSlug(dto.Name);

            var repository = _unitOfWork.GetRepository<Category, Guid>();
            var existingCategory = await repository.GetOneAsync(c => c.Slug == slug);

            var category = _mapper.Map<Category>(dto);
            category.Slug = slug;

            await _unitOfWork.GetRepository<Category, Guid>().AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Category);

            return ApiResponse<Guid>.SuccessResponse(category.Id, "Category created successfully.");
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var category =
                await _unitOfWork.GetRepository<Category, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");
            await _unitOfWork.GetRepository<Category, Guid>().DeleteAsync(category);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Category);

            return ApiResponse.SuccessResponse("Category deleted successfully.");
        }

        public async Task<ApiResponse> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var currentUserId =
                _currentUserService.UserId
                ?? throw new UnauthorizedException("User is not authenticated");

            var repository = _unitOfWork.GetRepository<Category, Guid>();
            var category =
                await repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");

            if (dto.Name != category.Name)
                category.Slug = SlugifyHelper.GenerateSlug(dto.Name);

            _mapper.Map(dto, category);

            category.LastModifiedBy = currentUserId;

            await repository.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Category);

            return ApiResponse.SuccessResponse("Category updated successfully.");
        }

        public async Task<ApiResponse<PagedResult<CategoryAdminDto>>> AdminGetSearchAsync(CategorySearchDto searchModel)
        {
            var cacheKey = CacheKeys.CategoryPaged(searchModel).WithRole(Domain.Enums.UserRole.Admin);
            var result = await _cacheService.GetAsync<PagedResult<CategoryAdminDto>>(cacheKey);
            if (result != null)
            {
                _logger.LogInformation("Categories retrieved from cache with admin role");
                return ApiResponse<PagedResult<CategoryAdminDto>>.SuccessResponse(result);
            }

            var query = await _unitOfWork.GetAdminRepository<Category, Guid>().GetQueryAsync();

            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                query = query.Where(t => t.Name != null && t.Name.Contains(searchModel.SearchTerm));
            }

            query = query.ApplySorting(searchModel.OrderBy, searchModel.IsDescending);
            int totalCount = query.Count();
            query = query.ApplyPagination(searchModel.CurrentPage, searchModel.PageSize);

            var categories = query.AsEnumerable();
            var userIds = categories
                .Select(t => t.CreatedBy)
                .Union(categories.Where(t => t.LastModifiedBy != Guid.Empty).Select(t => t.LastModifiedBy))
                .ToList();

            var users = (await _unitOfWork.GetRepository<DomainUser, Guid>().GetQueryAsync())
                .Where(u => userIds.Contains(u.Id))
                .ToList();

            var categoryAdminDtos = categories.Select(cate =>
            {
                var dto = _mapper.Map<CategoryAdminDto>(cate);
                dto.CreatedByName = users.FirstOrDefault(u => u.Id == cate.CreatedBy)?.FullName ?? string.Empty;
                dto.LastModifiedByName = cate.LastModifiedBy != Guid.Empty
                    ? users.FirstOrDefault(u => u.Id == cate.LastModifiedBy)?.FullName
                    : string.Empty;
                return dto;
            }).ToList();

            var metadata = new PagingMetadata
            {
                CurrentPage = searchModel.CurrentPage,
                PageSize = searchModel.PageSize,
                TotalCount = totalCount
            };

            var pagedResult = new PagedResult<CategoryAdminDto>
            {
                Items = categoryAdminDtos,
                Metadata = metadata
            };

            await _cacheService.SetAsync(
                cacheKey,
                pagedResult,
                tags: [CacheTags.Category]
            );

            _logger.LogInformation($"Categories retrieved successfully with admin role");

            return ApiResponse<PagedResult<CategoryAdminDto>>.SuccessResponse(
                pagedResult,
                "Categories retrieved successfully"
            );
        }
        #endregion
    }
}
