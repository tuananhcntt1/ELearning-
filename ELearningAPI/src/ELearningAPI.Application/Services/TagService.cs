using System.Net;
using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ELearningAPI.Application.Services
{
    public class TagService : ITagService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<TagService> _logger;

        public TagService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ICurrentUserService currentUserService,
            ILogger<TagService> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        #region User
        public async Task<ApiResponse<IEnumerable<TagDto>>> GetAllAsync()
        {
            var tags = await _cacheService.GetOrSetAsync<IEnumerable<TagDto>>(
                CacheKeys.AllTags,
                async _ =>
                {
                    var tags = await _unitOfWork
                        .GetRepository<Tag, Guid>()
                        .GetQueryAsync();

                    _logger.LogInformation($"Courses retrieved successfully");
                    return _mapper.Map<IEnumerable<TagDto>>(tags);
                },
                tags: [CacheTags.Tag]
            );

            _logger.LogInformation($"Tags retrieved successfully");
            return ApiResponse<IEnumerable<TagDto>>.SuccessResponse(tags);
        }

        public async Task<ApiResponse<TagDto>> GetByIdAsync(Guid id)
        {
            var tag = await _cacheService.GetOrSetAsync<TagDto>(
                CacheKeys.TagById(id),
                async _ =>
                {
                    var tag = await _unitOfWork.GetRepository<Tag, Guid>().GetByIdAsync(id)
                              ?? throw new NotFoundException("Tag not found.");
                    return _mapper.Map<TagDto>(tag);
                },
                tags: [CacheTags.Tag]
            );

            _logger.LogInformation($"Tag with id '{id}' retrieved successfully");
            return ApiResponse<TagDto>.SuccessResponse(tag, "Retrieve tag successfully");
        }

        public async Task<ApiResponse<TagDto>> GetBySlugAsync(string slug)
        {
            var tag = await _cacheService.GetOrSetAsync<TagDto>(
                CacheKeys.TagBySlug(slug),
                async _ =>
                {
                    var tag = await _unitOfWork.GetRepository<Tag, Guid>().GetOneAsync(t => t.Slug.Equals(slug))
                              ?? throw new NotFoundException("Tag not found.");
                    return _mapper.Map<TagDto>(tag);
                },
                tags: [CacheTags.Tag]
            );

            _logger.LogInformation($"Tag with slug '{slug}' retrieved successfully");
            return ApiResponse<TagDto>.SuccessResponse(tag, "Retrieve tag successfully");
        }

        #endregion

        #region Admin

        public async Task<ApiResponse<Guid>> CreateAsync(CreateTagDto dto)
        {
            var slug = SlugifyHelper.GenerateSlug(dto.Name);
            var repository = _unitOfWork.GetRepository<Tag, Guid>();
            var tag = _mapper.Map<Tag>(dto);

            tag.Slug = slug;

            await repository.AddAsync(tag);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Tag);

            _logger.LogInformation($"Tag created successfully");
            return ApiResponse<Guid>.SuccessResponse(tag.Id, "Tag created successfully.", HttpStatusCode.Created);
        }

        public async Task<ApiResponse> UpdateAsync(Guid id, UpdateTagDto dto)
        {
            if (!id.Equals(dto.Id))
            {
                throw new BadRequestException("Tag ID in the URL does not match the ID in the DTO.");
            }
            var repository = _unitOfWork.GetRepository<Tag, Guid>();
            var tag =
                await repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Tag not found.");

            if (tag.Name != dto.Name)
            {
                var newSlug = SlugifyHelper.GenerateSlug(dto.Name);

                tag.Slug = newSlug;
            }

            _mapper.Map(dto, tag);
            await repository.UpdateAsync(tag);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Tag);

            _logger.LogInformation($"Tag with id '{id}' updated successfully");
            return ApiResponse.SuccessResponse("Tag updated successfully.");
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var tag =
                await _unitOfWork.GetRepository<Tag, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Tag not found.");
            await _unitOfWork.GetRepository<Tag, Guid>().DeleteAsync(tag);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Tag);

            _logger.LogInformation($"Tag with id '{id}' deleted successfully");
            return ApiResponse.SuccessResponse("Tag deleted successfully.");
        }

        public async Task<ApiResponse<PagedResult<TagAdminDto>>> AdminGetSearchAsync(TagSearchDto searchModel)
        {
            var cacheKey = CacheKeys.TagPaged(searchModel).WithRole(Domain.Enums.UserRole.Admin);
            var result = await _cacheService.GetAsync<PagedResult<TagAdminDto>>(cacheKey);
            if (result != null)
            {
                _logger.LogInformation("Tags retrieved from cache with admin role");
                return ApiResponse<PagedResult<TagAdminDto>>.SuccessResponse(result);
            }

            var tagsQuery = await _unitOfWork.GetAdminRepository<Tag, Guid>().GetQueryAsync();

            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var term = searchModel.SearchTerm;
                tagsQuery = tagsQuery.Where(t =>
                    (t.Name != null && t.Name.Contains(term))
                );
            }

            tagsQuery = tagsQuery.ApplySorting(searchModel.OrderBy, searchModel.IsDescending);
            int totalCount = tagsQuery.Count();
            tagsQuery = tagsQuery.ApplyPagination(searchModel.CurrentPage, searchModel.PageSize);

            var tags = tagsQuery.AsEnumerable();

            var userIds = tags
                .Select(t => t.CreatedBy)
                .Union(tags.Where(t => t.LastModifiedBy != Guid.Empty).Select(t => t.LastModifiedBy))
                .ToList();

            var users = (await _unitOfWork.GetRepository<DomainUser, Guid>().GetQueryAsync())
                .Where(u => userIds.Contains(u.Id))
                .ToList();

            var tagAdminDtos = tags.Select(tag =>
            {
                var dto = _mapper.Map<TagAdminDto>(tag);
                dto.CreatedByName = users.FirstOrDefault(u => u.Id == tag.CreatedBy)?.FullName ?? string.Empty;
                dto.LastModifiedByName = tag.LastModifiedBy != Guid.Empty
                    ? users.FirstOrDefault(u => u.Id == tag.LastModifiedBy)?.FullName
                    : string.Empty;
                return dto;
            }).ToList();

            var metadata = new PagingMetadata
            {
                CurrentPage = searchModel.CurrentPage,
                PageSize = searchModel.PageSize,
                TotalCount = totalCount
            };

            var pagedResult = new PagedResult<TagAdminDto>
            {
                Items = tagAdminDtos,
                Metadata = metadata
            };

            await _cacheService.SetAsync(
                cacheKey,
                pagedResult,
                tags: [CacheTags.Tag]
            );

            _logger.LogInformation($"Tags retrieved successfully with admin role");
            return ApiResponse<PagedResult<TagAdminDto>>.SuccessResponse(
                pagedResult,
                "Tag retrieved successfully"
            );
        }

        #endregion
    }
}
