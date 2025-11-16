using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net;

namespace ELearningAPI.Application.Services
{
    public class LessonService : ILessonService
    {
        private readonly ILogger<LessonService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILinkedListService _linkedListService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ICacheService _cacheService;

        public LessonService(
            ILogger<LessonService> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILinkedListService linkedListService,
            ICurrentUserService currentUserService,
            ICacheService cacheService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _linkedListService = linkedListService ?? throw new ArgumentNullException(nameof(linkedListService));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<LessonDto>> CreateAsync(CreateLessonDto dto)
        {
            var newLesson = _mapper.Map<Lesson>(dto);
            newLesson.Id = Guid.NewGuid();
            newLesson.Slug = SlugifyHelper.GenerateSlug(newLesson.Title);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var query = await _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync();
                var lessons = query.Where(l => l.SectionId == dto.SectionId).ToList();

                if (!newLesson.PreviousId.HasValue && !newLesson.NextId.HasValue)
                {
                    var currentLastLesson = lessons.FirstOrDefault(l => l.NextId is null);

                    if (currentLastLesson is not null)
                    {
                        currentLastLesson.NextId = newLesson.Id;
                        newLesson.PreviousId = currentLastLesson.Id;
                        await _unitOfWork.GetRepository<Lesson, Guid>().UpdateAsync(currentLastLesson);
                    }
                }
                else
                {
                    await _linkedListService.InsertIntoLinkedListAsync(newLesson, lessons);
                }

                await _unitOfWork.GetRepository<Lesson, Guid>().AddAsync(newLesson);

                // Increase the lesson count for the course
                var section = await _unitOfWork.GetRepository<Section, Guid>().GetOneAsync(s => s.Id.Equals(dto.SectionId), s => s.Course);
                if (section != null && section.Course != null)
                {
                    section.Course.TotalLesson += 1;
                    await _unitOfWork.GetRepository<Course, Guid>().UpdateAsync(section.Course);
                }

                await _unitOfWork.CommitTransactionAsync();

                var response = _mapper.Map<LessonDto>(newLesson);
                await _cacheService.RemoveByTag(CacheTags.Lesson);

                _logger.LogInformation("Lesson with title '{Title}' created.", newLesson.Title);
                return ApiResponse<LessonDto>.SuccessResponse(
                    response,
                    "Lesson created successfully.",
                    HttpStatusCode.Created
                );
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError("Failed to create lesson with title '{Title}'. Rolling back transaction.", newLesson.Title);
                throw;
            }
        }

        public async Task<ApiResponse<LessonDto>> GetByIdAsync(Guid id)
        {
            var lesson =
                await _unitOfWork.GetRepository<Lesson, Guid>().GetByIdAsync(id, includes: m => m.LessonMaterials)
                ?? throw new NotFoundException("Lesson not found.");
            var lessonDto = _mapper.Map<LessonDto>(lesson);
            var userLessonProressRepo = _unitOfWork.GetRepository<UserLessonProgress, Guid>();
            var userLessonProgress = await userLessonProressRepo.GetOneAsync(
                x => x.UserId == _currentUserService.UserId && x.LessonId == id);
            if (userLessonProgress != null)
            {
                lessonDto.UserLessonProgress.IsCompleted = userLessonProgress.IsCompleted;
                lessonDto.UserLessonProgress.CompletedAt = userLessonProgress.CompletedAt;
                lessonDto.UserLessonProgress.WatchTimeInSeconds = userLessonProgress.WatchTimeInSeconds;
            }
            return ApiResponse<LessonDto>.SuccessResponse(lessonDto);
        }

        public async Task<ApiResponse<LessonDto>> GetBySlugAsync(string slug)
        {
            var lesson = await _unitOfWork.GetRepository<Lesson, Guid>()
                .GetOneAsync(l => l.Slug == slug)
                ?? throw new NotFoundException($"Lesson with slug: [{slug}] not found.");
            var lessonDto = _mapper.Map<LessonDto>(lesson);
            var userLessonProressRepo = _unitOfWork.GetRepository<UserLessonProgress, Guid>();
            var userLessonProgress = await userLessonProressRepo.GetOneAsync(
                x => x.UserId == _currentUserService.UserId && x.LessonId == lesson.Id);
            if (userLessonProgress != null)
            {
                lessonDto.UserLessonProgress.IsCompleted = userLessonProgress.IsCompleted;
                lessonDto.UserLessonProgress.CompletedAt = userLessonProgress.CompletedAt;
                lessonDto.UserLessonProgress.WatchTimeInSeconds = userLessonProgress.WatchTimeInSeconds;
            }
            return ApiResponse<LessonDto>.SuccessResponse(lessonDto);
        }

        public async Task<ApiResponse<IEnumerable<LessonDto>>> GetBySectionIdAsync(Guid sectionId)
        {
            var lessonQuery = await _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync();
            var lessons = lessonQuery
                .Where(l => l.SectionId == sectionId)
                .ToList();

            if (lessons.Count != 0)
            {
                lessons = _linkedListService.OrderByLinkedList(
                        lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                );
            }

            var response = _mapper.Map<IEnumerable<LessonDto>>(lessons);

            return ApiResponse<IEnumerable<LessonDto>>.SuccessResponse(response);
        }

        public async Task<ApiResponse<LessonDto>> UpdateAsync(Guid id, UpdateLessonDto dto)
        {
            if (id != dto.Id)
            {
                throw new BadRequestException("Lesson ID mismatch.");
            }

            var existingLesson = await _unitOfWork.GetRepository<Lesson, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException($"Section with ID '{id}' not found.");
            existingLesson.Slug = SlugifyHelper.GenerateSlug(dto.Title);

            if (dto.PreviousId.HasValue && dto.PreviousId == existingLesson.PreviousId &&
                dto.NextId.HasValue && dto.NextId == existingLesson.NextId)
            {
                var notMovedLesson = _mapper.Map(dto, existingLesson);

                await _unitOfWork.GetRepository<Lesson, Guid>().UpdateAsync(notMovedLesson);
                await _unitOfWork.SaveChangesAsync();

                var response = _mapper.Map<LessonDto>(notMovedLesson);
                await _cacheService.RemoveByTag(CacheTags.Lesson);

                _logger.LogInformation("Updating lesson with ID {Id}.", id);
                return ApiResponse<LessonDto>.SuccessResponse(
                    response,
                    "Lesson updated successfully."
                );
            }

            var query = await _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync();
            var lessons = query.Where(s => s.SectionId == existingLesson.SectionId).ToList();

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _linkedListService.RemoveFromLinkedListAsync(existingLesson, lessons);

                var updatedLesson = _mapper.Map(dto, existingLesson);

                if (!updatedLesson.PreviousId.HasValue && !updatedLesson.NextId.HasValue)
                {
                    var currentLastLesson = lessons
                        .FirstOrDefault(s => s.NextId == null && s.Id != updatedLesson.Id);

                    if (currentLastLesson != null)
                    {
                        currentLastLesson.NextId = updatedLesson.Id;
                        updatedLesson.PreviousId = currentLastLesson.Id;
                        await _unitOfWork.GetRepository<Lesson, Guid>().UpdateAsync(currentLastLesson);
                    }
                }
                else
                {
                    await _linkedListService.InsertIntoLinkedListAsync(updatedLesson, lessons);
                }

                await _unitOfWork.GetRepository<Lesson, Guid>().UpdateAsync(updatedLesson);
                await _unitOfWork.CommitTransactionAsync();

                var response = _mapper.Map<LessonDto>(updatedLesson);
                await _cacheService.RemoveByTag(CacheTags.Lesson);

                _logger.LogInformation("Updating lesson with ID {Id}.", id);
                return ApiResponse<LessonDto>.SuccessResponse(
                    response,
                    "Lesson updated successfully."
                );
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError("Failed to update lesson with ID {Id}. Rolling back transaction.", id);
                throw;
            }
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var lessonToDelete = await _unitOfWork.GetRepository<Lesson, Guid>().GetByIdAsync(id)
                ?? throw new NotFoundException("Lesson not found.", nameof(id));

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var query = await _unitOfWork.GetRepository<Lesson, Guid>().GetQueryAsync();
                var lessons = query.Where(l => l.SectionId == lessonToDelete.SectionId && !l.IsDeleted).ToList();

                // Remove lesson from linked list
                await _linkedListService.RemoveFromLinkedListAsync(lessonToDelete, lessons);

                // Soft delete the lesson
                await _unitOfWork.GetRepository<Lesson, Guid>().DeleteAsync(lessonToDelete);

                // Update the course total lessons count
                var section = await _unitOfWork.GetRepository<Section, Guid>().GetByIdAsync(lessonToDelete.SectionId, s => s.Course);
                if (section != null && section.Course != null)
                {
                    section.Course.TotalLesson -= 1;
                    await _unitOfWork.GetRepository<Course, Guid>().UpdateAsync(section.Course);
                }

                await _unitOfWork.CommitTransactionAsync();
                await _cacheService.RemoveByTag(CacheTags.Lesson);

                _logger.LogInformation("Lesson with ID {Id} deleted successfully.", id);
                return ApiResponse.SuccessResponse("Lesson deleted successfully.");
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError("Failed to delete lesson with ID {Id}. Rolling back transaction.", id);
                throw;
            }
        }

        public async Task<ApiResponse<int>> MarkLessonAsCompleted(Guid id)
        {
            var includes = new string[]
            {
                "Section.Course.Sections.Lessons",
                "Section.Course.Sections.Quiz.UserQuizzes",
                "Section.Course.UserCourses",
                "UserLessonProgresses"
            };

            var currentUserId =
                 _currentUserService.UserId
                 ?? throw new UnauthorizedException("User is not authenticated");

            var lesson = await _unitOfWork.GetRepository<Lesson, Guid>().GetOneAsync(l => l.Id.Equals(id), includes)
                ?? throw new NotFoundException("Lesson not found");

            var section = lesson.Section;

            var userCourse = lesson.Section!.Course.UserCourses
                .FirstOrDefault(uc => uc.UserId == currentUserId)
                ?? throw new BadRequestException("You are not enrolled in this course.");

            var userLessonProgress = lesson.UserLessonProgresses
                .FirstOrDefault(ulp => ulp.UserId == currentUserId && ulp.IsCompleted == true);

            if (userLessonProgress != null)
            {
                throw new BadRequestException("Lesson already marked as completed for this user.");
            }

            userLessonProgress = new UserLessonProgress
            {
                UserId = currentUserId,
                LessonId = lesson.Id,
                IsCompleted = true,
                CompletedAt = DateTime.Now,
                WatchTimeInSeconds = 0
            };
            lesson.UserLessonProgresses.Add(userLessonProgress);

            userCourse.CompletedLesson += 1;

            var learingProgress = CourseHelper.GetUserCourseProgressAsync(lesson.Section.Course, _currentUserService);

            if (learingProgress == 100)
            {
                userCourse.Status = UserCourseStatus.Completed;
                userCourse.CompletedAt = DateTime.Now;
            }

            await _unitOfWork.GetRepository<Lesson, Guid>().UpdateAsync(lesson);

            await _unitOfWork.SaveChangesAsync();

            await _cacheService.RemoveByTag(CacheTags.User);

            _logger.LogInformation($"Lesson marked as completed.");
            return ApiResponse<int>.SuccessResponse(
                learingProgress,
                "Lesson marked as completed.",
                HttpStatusCode.Created);
        }
    }
}
