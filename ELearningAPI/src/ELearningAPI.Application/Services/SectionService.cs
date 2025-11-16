using AutoMapper;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Net;

namespace ELearningAPI.Application.Services
{
    public class SectionService : ISectionService
    {
        private readonly ILogger<SectionService> _logger;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILinkedListService _linkedListService;
        private readonly ICacheService _cacheService;

        public SectionService(
            ILogger<SectionService> logger,
            IUnitOfWork uow,
            IMapper mapper,
            ILinkedListService linkedListService,
            ICacheService cacheService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _linkedListService = linkedListService ?? throw new ArgumentNullException(nameof(linkedListService));
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<SectionDto>> CreateAsync(CreateSectionDto dto)
        {
            var newSection = _mapper.Map<Section>(dto);
            newSection.Id = Guid.NewGuid();

            await _uow.BeginTransactionAsync();
            try
            {
                var query = await _uow.GetRepository<Section, Guid>().GetQueryAsync();
                var sections = query.Where(s => s.CourseId == dto.CourseId)
                        .ToList();

                // If the section is not linked to any other section, it will be added at the end of the list
                if (!newSection.PreviousId.HasValue && !newSection.NextId.HasValue)
                {
                    var currentLastSection = sections
                        .FirstOrDefault(s => s.NextId is null);

                    if (currentLastSection is not null)
                    {
                        currentLastSection.NextId = newSection.Id;
                        newSection.PreviousId = currentLastSection.Id;
                        await _uow.GetRepository<Section, Guid>().UpdateAsync(currentLastSection);
                    }
                }
                else
                {
                    // If the section is linked to other sections, insert it into the linked list
                    // The previous and next section is ensured by the validator to be adjacent or if only one of PreviousId or NextId is set, it will be the head or tail section respectively
                    await _linkedListService.InsertIntoLinkedListAsync(newSection, sections);
                }

                await _uow.GetRepository<Section, Guid>().AddAsync(newSection);

                await _uow.CommitTransactionAsync();

                // Ensure the section's lessons are ordered by linked list
                if (newSection.Lessons.Any())
                {
                    newSection.Lessons = _linkedListService.OrderByLinkedList(
                        newSection.Lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                    );
                }

                var response = _mapper.Map<SectionDto>(newSection);
                await _cacheService.RemoveByTag(CacheTags.Section);

                _logger.LogInformation($"Section with title '{newSection.Name}' created.");
                return ApiResponse<SectionDto>.SuccessResponse(
                    response,
                    "Section created successfully.",
                    HttpStatusCode.Created
                );
            }
            catch
            {
                await _uow.RollbackTransactionAsync();
                _logger.LogError($"Failed to create section with title '{newSection.Name}'. Rolling back transaction.");
                throw;
            }
        }

        public async Task<ApiResponse<IEnumerable<SectionDto>>> GetByCourseIdAsync(Guid courseId)
        {
            var includeProperties = new Expression<Func<Section, object>>[]
            {
                section => section.Quiz!,
                section => section.Lessons,
            };

            var query = await _uow.GetRepository<Section, Guid>().GetQueryAsync(includeProperties);
            var sections = query.Where(section => section.CourseId == courseId).ToList();

            // Ensure the sections are ordered by linked list
            if (sections.Any())
            {
                sections = _linkedListService.OrderByLinkedList(
                    sections.ToList(),
                    s => s.Id,
                    s => s.PreviousId,
                    s => s.NextId
                );

                // Ensure each section's lessons are also ordered by linked list
                foreach (var section in sections)
                {
                    section.Lessons = _linkedListService.OrderByLinkedList(
                        section.Lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                    );
                }
            }

            var response = _mapper.Map<IEnumerable<SectionDto>>(sections);

            _logger.LogInformation($"Retrieved {response.Count()} sections for course ID '{courseId}'.");
            return ApiResponse<IEnumerable<SectionDto>>.SuccessResponse(
                response,
                "Sections retrieved successfully."
            );
        }

        public async Task<ApiResponse<SectionDto>> GetByIdAsync(Guid id)
        {
            var includeProperties = new Expression<Func<Section, object>>[]
            {
                section => section.Course,
                section => section.Quiz!,
                section => section.Lessons,
            };

            var section = await _uow.GetRepository<Section, Guid>().GetByIdAsync(id, includeProperties);
            if (section == null)
            {
                throw new NotFoundException($"Section with ID '{id}' not found.");
            }

            // Ensure the section's lessons are ordered by linked list
            if (section.Lessons.Any())
            {
                section.Lessons = _linkedListService.OrderByLinkedList(
                    section.Lessons.ToList(),
                    l => l.Id,
                    l => l.PreviousId,
                    l => l.NextId
                );
            }

            var response = _mapper.Map<SectionDto>(section);

            _logger.LogInformation($"Retrieving section with ID {id}.");
            return ApiResponse<SectionDto>.SuccessResponse(
                response,
                "Section retrieved successfully."
            );
        }

        public async Task<ApiResponse<SectionDto>> UpdateAsync(Guid id, UpdateSectionDto dto)
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Section ID mismatch.");
            }

            var existingSection = await _uow.GetRepository<Section, Guid>().GetByIdAsync(id);
            if (existingSection == null)
            {
                throw new NotFoundException($"Section with ID '{id}' not found.");
            }

            // Check if the section is not moved
            if (dto.PreviousId.HasValue && dto.PreviousId == existingSection.PreviousId &&
                dto.NextId.HasValue && dto.NextId == existingSection.NextId)
            {
                var notMovedSection = _mapper.Map(dto, existingSection);

                await _uow.GetRepository<Section, Guid>().UpdateAsync(notMovedSection);
                await _uow.SaveChangesAsync();

                // Ensure the section's lessons are ordered by linked list
                if (notMovedSection.Lessons.Any())
                {
                    notMovedSection.Lessons = _linkedListService.OrderByLinkedList(
                        notMovedSection.Lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                    );
                }

                var response = _mapper.Map<SectionDto>(notMovedSection);
                await _cacheService.RemoveByTag(CacheTags.Section);

                _logger.LogInformation($"Updating section with ID {id}.");
                return ApiResponse<SectionDto>.SuccessResponse(
                    response,
                    "Section updated successfully."
                );
            }

            var query = await _uow.GetRepository<Section, Guid>().GetQueryAsync();
            var sections = query.Where(s => s.CourseId == existingSection.CourseId).ToList();

            await _uow.BeginTransactionAsync();
            try
            {
                // Remove existing section from linked list
                await _linkedListService.RemoveFromLinkedListAsync(existingSection, sections);

                var updatedSection = _mapper.Map(dto, existingSection);

                // If the section is not linked to any other section, it will be added at the end of the list
                if (!updatedSection.PreviousId.HasValue && !updatedSection.NextId.HasValue)
                {
                    var currentLastSection = sections
                        .FirstOrDefault(s => s.NextId == null && s.Id != updatedSection.Id);

                    if (currentLastSection != null)
                    {
                        currentLastSection.NextId = updatedSection.Id;
                        updatedSection.PreviousId = currentLastSection.Id;
                        await _uow.GetRepository<Section, Guid>().UpdateAsync(currentLastSection);
                    }
                }
                else
                {
                    // If the section is linked to other sections, insert it into the linked list
                    // The previous and next section is ensured by the validator to be adjacent or if only one of PreviousId or NextId is set, it will be the head or tail section respectively
                    await _linkedListService.InsertIntoLinkedListAsync(updatedSection, sections);
                }

                await _uow.GetRepository<Section, Guid>().UpdateAsync(updatedSection);

                await _uow.CommitTransactionAsync();

                // Ensure the section's lessons are ordered by linked list
                if (updatedSection.Lessons.Any())
                {
                    updatedSection.Lessons = _linkedListService.OrderByLinkedList(
                        updatedSection.Lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                    );
                }

                var response = _mapper.Map<SectionDto>(updatedSection);
                await _cacheService.RemoveByTag(CacheTags.Section);

                _logger.LogInformation($"Updating section with ID {id}.");
                return ApiResponse<SectionDto>.SuccessResponse(
                    response,
                    "Section updated successfully."
                );
            }
            catch
            {
                await _uow.RollbackTransactionAsync();
                _logger.LogError($"Failed to update section with ID {id}. Rolling back transaction.");
                throw;
            }
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var existingSection = await _uow.GetRepository<Section, Guid>().GetByIdAsync(id);
            if (existingSection == null)
            {
                throw new NotFoundException($"Section with ID '{id}' not found.");
            }

            await _uow.BeginTransactionAsync();
            try
            {
                var query = await _uow.GetRepository<Section, Guid>().GetQueryAsync();
                var sections = query.Where(s => s.CourseId == existingSection.CourseId).ToList();

                // Remove existing section from linked list
                await _linkedListService.RemoveFromLinkedListAsync(existingSection, sections);

                // Delete the section
                await _uow.GetRepository<Section, Guid>().DeleteAsync(existingSection);

                // Update the course total lessons count
                var course = await _uow.GetRepository<Course, Guid>().GetByIdAsync(existingSection.CourseId);
                if (course != null)
                {
                    course.TotalLesson -= existingSection.Lessons.Count;
                    await _uow.GetRepository<Course, Guid>().UpdateAsync(course);
                }

                await _uow.CommitTransactionAsync();

                await _cacheService.RemoveByTag(CacheTags.Section);

                _logger.LogInformation($"Section with ID {id} deleted successfully.");
                return ApiResponse<SectionDto>.SuccessResponse(
                    "Section deleted successful"
                );
            }
            catch
            {
                await _uow.RollbackTransactionAsync();
                _logger.LogError($"Failed to delete section with ID {id}. Rolling back transaction.");
                throw;
            }
        }
    }
}
