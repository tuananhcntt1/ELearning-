using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Net;

namespace ELearningAPI.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ILogger<CourseService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILinkedListService _linkedListService;
        private readonly ICacheService _cacheService;

        public CourseService(
            ILogger<CourseService> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICurrentUserService currentUserService,
            ILinkedListService linkedListService,
            ICacheService cacheService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _linkedListService = linkedListService ?? throw new ArgumentNullException(nameof(linkedListService));
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        }

        #region User
        public async Task<ApiResponse<IEnumerable<CourseDto>>> GetAllAsync()
        {
            var currentUserId = _currentUserService.UserId;
            var includeProperties = new Expression<Func<Course, object>>[]
            {
                c => c.Category,
                c => c.Instructor,
                c => c.Sections,
                c => c.Tags
            };

            if (currentUserId is not null)
            {
                includeProperties = [.. includeProperties, c => c.UserCourses];
            }

            var query = await _unitOfWork.GetRepository<Course, Guid>().GetQueryAsync(includeProperties);
            var response = _mapper.Map<IEnumerable<CourseDto>>(query.AsEnumerable());

            _logger.LogInformation("Retrieving all courses.");
            return ApiResponse<IEnumerable<CourseDto>>.SuccessResponse(
                response,
                "Courses retrieved successfully."
            );
        }

        public async Task<ApiResponse<CourseDetailDto>> GetByIdAsync(Guid id)
        {
            return await GetCourseDetailAsync(c => c.Id.Equals(id), nameof(id).ToUpper(), id.ToString());
        }

        public async Task<ApiResponse<CourseDetailDto>> GetBySlugAsync(string slug)
        {
            return await GetCourseDetailAsync(c => c.Slug.Equals(slug), nameof(slug), slug);
        }

        /// <summary>
        /// Retrieves detailed course information based on the specified predicate with related entities included.
        /// </summary>
        /// <param name="predicate">The condition to filter courses.</param>
        /// <param name="keyName">The name of the key field used for error messaging (e.g., "ID", "slug").</param>
        /// <param name="keyValue">The value of the key field used for error messaging.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an ApiResponse with CourseDetailDto if found.
        /// </returns>
        /// <exception cref="NotFoundException">
        /// Thrown when no course matching the specified predicate is found.
        /// </exception>
        /// <remarks>
        /// <para>
        /// This method includes different related entities based on user authentication status:
        /// </para>
        /// <list type="bullet">
        /// <item><description>For all users: Category, Instructor, Sections, Quiz, Lessons, and Tags</description></item>
        /// <item><description>For authenticated users: Additionally includes UserCourses, UserQuizzes, and UserLessonProgresses</description></item>
        /// </list>
        /// <para>
        /// For authenticated users, the response includes enrollment status and progress tracking for quizzes and lessons.
        /// </para>
        /// </remarks>
        private async Task<ApiResponse<CourseDetailDto>> GetCourseDetailAsync(Expression<Func<Course, bool>> predicate, string keyName, string keyValue)
        {
            var currentUserId = _currentUserService.UserId;
            var includePaths = new string[]
            {
                "Category",
                "Instructor",
                "Sections",
                "Sections.Quiz",
                "Sections.Lessons",
                "Tags"
            };

            // If the user is not authenticated, we don't include UserCourses to avoid unnecessary data exposure
            if (currentUserId is not null)
            {
                includePaths = [.. includePaths,
                    "UserCourses",
                    "Sections.Quiz.UserQuizzes",
                    "Sections.Lessons.UserLessonProgresses"
                ];
            }

            var course = await _unitOfWork.GetRepository<Course, Guid>().GetOneAsync(predicate, includePaths);

            if (course == null)
            {
                throw new NotFoundException($"Course with {keyName} {keyValue} not found.");
            }

            // If the course has sections and lessons, order them by their linked list structure
            if (course.Sections.Any())
            {
                course.Sections = _linkedListService.OrderByLinkedList(
                    course.Sections.ToList(),
                    s => s.Id,
                    s => s.PreviousId,
                    s => s.NextId
                );

                foreach (var section in course.Sections)
                {
                    section.Lessons = _linkedListService.OrderByLinkedList(
                        section.Lessons.ToList(),
                        l => l.Id,
                        l => l.PreviousId,
                        l => l.NextId
                    );
                }
            }

            var response = _mapper.Map<CourseDetailDto>(course);

            if (currentUserId is not null)
            {
                response.IsEnrolled = course.UserCourses.Any(uc => uc.UserId == currentUserId);
                response.Sections = response.Sections.Select(section =>
                {
                    if (section.Quiz is not null)
                    {
                        section.Quiz.IsPassed = course.Sections
                            .Where(s => s.Quiz is not null && s.Quiz.Id == section.Quiz.Id)
                            .SelectMany(s => s.Quiz!.UserQuizzes)
                            .Any(uq => uq.QuizId == section.Quiz.Id && uq.UserId.Equals(currentUserId) && uq.IsPassed);
                    }

                    section.Lessons = section.Lessons.Select(lesson =>
                    {
                        lesson.IsCompleted = course.Sections
                            .SelectMany(s => s.Lessons)
                            .SelectMany(l => l.UserLessonProgresses)
                            .Any(lp => lp.LessonId == lesson.Id && lp.UserId.Equals(currentUserId) && lp.IsCompleted);
                        return lesson;
                    });

                    return section;
                });
                response.LearningProgress = CourseHelper.GetUserCourseProgressAsync(course, _currentUserService);
            }

            return ApiResponse<CourseDetailDto>.SuccessResponse(
                response,
                "Course retrieved successfully");
        }

        public async Task<ApiResponse<PagedResult<CourseDto>>> GetListCourseWithSearchModelAsync(CourseSearchDto searchModel)
        {
            var currentUserId = _currentUserService.UserId;

            var cacheKey = currentUserId.HasValue ?
                CacheKeys.CoursePaged(searchModel).WithUser(currentUserId.Value) :
                CacheKeys.CoursePaged(searchModel);
            var result = await _cacheService.GetAsync<PagedResult<CourseDto>>(cacheKey);
            if (result is not null)
            {
                _logger.LogInformation($"Retrieved courses from cache with key: {cacheKey}");
                return ApiResponse<PagedResult<CourseDto>>.SuccessResponse(
                    result,
                    "Courses retrieved successfully from cache"
                );
            }

            var includeProperties = new Expression<Func<Course, object>>[]
            {
                c => c.Category,
                c => c.Instructor,
                c => c.Sections,
                c => c.Tags
            };

            if (currentUserId is not null)
            {
                includeProperties = [.. includeProperties, c => c.UserCourses];
            }

            var query = await _unitOfWork.GetRepository<Course, Guid>().GetQueryAsync(includeProperties);
            query = query.Where(c => c.Category != null || c.Category!.IsDeleted == false);
            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var term = searchModel.SearchTerm;
                query = query.Where(c =>
                    (c.Title != null && c.Title.Contains(term)) ||
                    (c.Description != null && c.Description.Contains(term)) ||
                    (c.ShortDescription != null && c.ShortDescription.Contains(term))
                );
            }
            if (searchModel.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == searchModel.CategoryId.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchModel.CategorySlug))
            {
                query = query.Where(c => c.Category.Slug.Equals(searchModel.CategorySlug));
            }
            if (searchModel.Level.HasValue)
            {
                query = query.Where(c => (int)c.Level == searchModel.Level.Value);
            }
            if (searchModel.TagId.HasValue)
            {
                query = query.Where(c => c.Tags.Any(t => t.Id == searchModel.TagId.Value));
            }
            if (!string.IsNullOrWhiteSpace(searchModel.TagSlug))
            {
                query = query.Where(c => c.Tags.Any(t => t.Slug.Equals(searchModel.TagSlug)));
            }

            if (!string.IsNullOrWhiteSpace(searchModel.OrderBy) && searchModel.OrderBy.Equals("Level", StringComparison.OrdinalIgnoreCase))
            {
                query = searchModel.IsDescending
                    ? query.OrderByDescending(c =>
                        c.Level.ToString() == "Beginner" ? 0 :
                        c.Level.ToString() == "Intermediate" ? 1 :
                        c.Level.ToString() == "Advanced" ? 2 : 99)
                    : query.OrderBy(c =>
                        c.Level.ToString() == "Beginner" ? 0 :
                        c.Level.ToString() == "Intermediate" ? 1 :
                        c.Level.ToString() == "Advanced" ? 2 : 99);
            }
            else
            {
                query = query.ApplySorting(searchModel.OrderBy, searchModel.IsDescending);
            }
            int totalCount = query.Count();
            query = query.ApplyPagination(searchModel.CurrentPage, searchModel.PageSize);

            var pagedCourses = query.ToList();
            var courseDtos = _mapper.Map<List<CourseDto>>(pagedCourses);
            var metadata = new PagingMetadata
            {
                CurrentPage = searchModel.CurrentPage,
                PageSize = searchModel.PageSize,
                TotalCount = totalCount
            };

            var pagedResult = new PagedResult<CourseDto>
            {
                Items = courseDtos,
                Metadata = metadata
            };

            await _cacheService.SetAsync(
                cacheKey,
                pagedResult,
                [
                    CacheTags.Course,
                    CacheTags.Category,
                    CacheTags.Tag,
                    CacheTags.Section,
                    CacheTags.Lesson,
                    CacheTags.Quiz,
                    CacheTags.User
                 ]
             );

            _logger.LogInformation($"Courses retrieved successfully");
            return ApiResponse<PagedResult<CourseDto>>.SuccessResponse(
                pagedResult,
                "Courses retrieved successfully"
            );
        }

        public async Task<ApiResponse> EnrollCourseAsync(Guid courseId)
        {
            var currentUserId = _currentUserService.UserId
                    ?? throw new UnauthorizedException("User is not authenticated");

            var courseRepo = _unitOfWork.GetRepository<Course, Guid>();
            var userCourseRepo = _unitOfWork.GetRepository<UserCourse, Guid>();

            var course = await courseRepo.GetByIdAsync(courseId) ?? throw new NotFoundException($"Course with ID {courseId} not found.");

            var existingEnrollment = await userCourseRepo
                .GetOneAsync(uc => uc.UserId == currentUserId && uc.CourseId == courseId);

            if (existingEnrollment != null)
            {
                throw new BadRequestException("You are already enrolled in this course.");
            }

            var userCourse = new UserCourse
            {
                UserId = currentUserId,
                CourseId = courseId,
                EnrolledAt = DateTime.Now,
                Status = UserCourseStatus.InProgress,
                CompletedLesson = 0
            };

            await userCourseRepo.AddAsync(userCourse);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.User);

            _logger.LogInformation($"User with ID {currentUserId} enrolled in course with ID {courseId}.");
            return ApiResponse.SuccessResponse("Enrolled in course successfully", HttpStatusCode.Created);
        }

        public async Task<ApiResponse<IEnumerable<CourseProgressDto>>> GetMyLearningProgressAsync(Guid userId, LearningProgressFilter filter)
        {
            var includePaths = new string[]
            {
                "Category",
                "Instructor",
                "Sections",
                "Sections.Lessons",
                "Sections.Quiz",
                "Sections.Quiz.UserQuizzes",
                "Tags",
                "UserCourses"
            };
            var query = await _unitOfWork.GetRepository<Course, Guid>().GetQueryAsync(includePaths);

            // Get courses that the user is enrolled in
            var courses = query.Where(c => c.UserCourses.Any(uc => uc.UserId == userId)).ToList();

            var response = new List<CourseProgressDto>();


            foreach (var course in courses)
            {
                var courseDto = _mapper.Map<CourseProgressDto>(course);
                courseDto.LearningProgress = CourseHelper.GetUserCourseProgressAsync(course, _currentUserService);

                // Filter based on learning progress
                switch (filter)
                {
                    case LearningProgressFilter.Completed:
                        if (courseDto.LearningProgress >= 100)
                            response.Add(courseDto);
                        break;
                    case LearningProgressFilter.Incompleted:
                        if (courseDto.LearningProgress < 100)
                            response.Add(courseDto);
                        break;
                    default:  // All
                        response.Add(courseDto);
                        break;
                }
            }

            await _cacheService.RemoveByTag(CacheTags.User);

            _logger.LogInformation($"Retrieved {response.Count} learning-progress items for user {userId} (filter={filter})");
            return ApiResponse<IEnumerable<CourseProgressDto>>.SuccessResponse(
                response,
                "Current user's learning progress retrieved successfully.");
        }

        #endregion

        #region Admin
        public async Task<ApiResponse<CourseDto>> CreateAsync(CreateCourseDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var currentUserId =
                    _currentUserService.UserId
                    ?? throw new UnauthorizedException("User is not authenticated");

                var course = _mapper.Map<Course>(dto);
                course.Slug = SlugifyHelper.GenerateSlug(dto.Title);

                // TODO: Add upload image feature

                // Build sections and lessons of the course
                course.Sections = BuildCourseSections(dto, course);
                course.TotalLesson = course.Sections.Sum(s => s.Lessons.Count);

                var tagQuery = await _unitOfWork.GetRepository<Tag, Guid>().GetQueryAsync();
                var selectedTags = tagQuery.Where(t => dto.TagIds.Contains(t.Id)).ToList();

                foreach (var tag in selectedTags)
                {
                    await _unitOfWork.GetRepository<Tag, Guid>().UpdateAsync(tag);
                    course.Tags.Add(tag);
                }

                course.InstructorId = currentUserId;

                await _unitOfWork.GetRepository<Course, Guid>().AddAsync(course);
                await _unitOfWork.CommitTransactionAsync();

                var response = _mapper.Map<CourseDto>(course);

                await _cacheService.RemoveByTag(CacheTags.Course);

                _logger.LogInformation($"Course with title '{course.Title}' created by user {currentUserId}.");
                return ApiResponse<CourseDto>.SuccessResponse(
                    response,
                    "Course created successfully.",
                    HttpStatusCode.Created
                );
            }
            catch
            {
                _logger.LogError("An error occurred while creating the course. Rolling back transaction.");
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private ICollection<Section> BuildCourseSections(CreateCourseDto dto, Course course)
        {
            var sections = new List<Section>();
            Section? lastSection = null;

            // Create sections for the course, define the PreviousId and NextId relationships
            for (int i = 0; i < dto.Sections.Count; i++)
            {
                var sectionDto = dto.Sections[i];
                var newSectionId = Guid.NewGuid();

                var section = new Section
                {
                    Id = newSectionId,
                    Name = sectionDto.Name,
                    CourseId = course.Id,
                    PreviousId = lastSection?.Id,
                    NextId = null
                };

                Lesson? lastLesson = null;

                // Create lessons for the section, define the PreviousId and NextId relationships
                for (int j = 0; j < dto.Sections[i].Lessons.Count; j++)
                {
                    var lessonDto = sectionDto.Lessons[j];
                    var newLessonId = Guid.NewGuid();

                    var lesson = new Lesson
                    {
                        Id = newLessonId,
                        Title = lessonDto.Title,
                        Slug = SlugifyHelper.GenerateSlug(lessonDto.Title),
                        Description = lessonDto.Description,
                        VideoUrl = lessonDto.VideoUrl,
                        Content = lessonDto.Content,
                        DurationInMinutes = lessonDto.DurationInMinutes,
                        PreviousId = lastLesson?.Id,
                        NextId = null
                    };

                    section.Lessons.Add(lesson);

                    if (lastLesson is not null)
                    {
                        lastLesson.NextId = newLessonId;
                    }

                    lastLesson = lesson;
                }

                sections.Add(section);

                if (lastSection is not null)
                {
                    lastSection.NextId = newSectionId;
                }

                lastSection = section;
            }

            return sections;
        }

        public async Task<ApiResponse<CourseDto>> UpdateAsync(Guid id, UpdateCourseDto dto)
        {
            if (!id.Equals(dto.Id))
            {
                throw new BadRequestException("Course ID in the URL does not match the ID in the DTO.");
            }

            var currentUserId =
                _currentUserService.UserId
                ?? throw new UnauthorizedException("User is not authenticated");

            var includeProperties = new Expression<Func<Course, object>>[]
            {
                c => c.Category,
                c => c.Instructor,
                c => c.Sections,
                c => c.Tags
            };

            var existingCourse = await _unitOfWork.GetRepository<Course, Guid>().GetByIdAsync(id, includeProperties);
            if (existingCourse == null)
            {
                throw new NotFoundException($"Course with ID {id} not found.");
            }

            if (!existingCourse.InstructorId.Equals(currentUserId))
            {
                throw new ForbiddenException("You don't have permission for this action");
            }

            if (!dto.Title.Equals(existingCourse.Title))
            {
                existingCourse.Slug = SlugifyHelper.GenerateSlug(dto.Title);
            }

            var tagQuery = await _unitOfWork.GetRepository<Tag, Guid>().GetQueryAsync();
            var selectedTags = tagQuery.Where(t => dto.TagIds.Contains(t.Id)).ToList();

            var updatedCourse = _mapper.Map(dto, existingCourse);

            var toRemove = updatedCourse.Tags
                .Where(t => !dto.TagIds.Contains(t.Id))
                .ToList();
            foreach (var tag in toRemove)
            {
                updatedCourse.Tags.Remove(tag);
            }

            var toAdd = selectedTags
                .Where(t => updatedCourse.Tags.All(et => et.Id != t.Id))
                .ToList();
            foreach (var tag in toAdd)
            {
                updatedCourse.Tags.Add(tag);
            }

            await _unitOfWork.GetRepository<Course, Guid>().UpdateAsync(updatedCourse);
            await _unitOfWork.SaveChangesAsync();

            var response = _mapper.Map<CourseDto>(updatedCourse);
            await _cacheService.RemoveByTag(CacheTags.Course);

            _logger.LogInformation($"Updating course with ID {id}.");
            return ApiResponse<CourseDto>.SuccessResponse(
                response,
                "Course updated successfully."
            );
        }

        public async Task<ApiResponse> DeleteAsync(Guid id)
        {
            var existingCourse = await _unitOfWork.GetRepository<Course, Guid>().GetByIdAsync(id);
            if (existingCourse == null)
            {
                throw new NotFoundException($"Course with ID {id} not found.");
            }

            await _unitOfWork.GetRepository<Course, Guid>().DeleteAsync(existingCourse);
            await _unitOfWork.SaveChangesAsync();
            await _cacheService.RemoveByTag(CacheTags.Course);

            _logger.LogInformation($"Course with ID {id} deleted successfully.");
            return ApiResponse.SuccessResponse(
                "Course deleted successfully."
            );
        }

        public async Task<ApiResponse<PagedResult<CourseAdminDto>>> AdminGetSearchAsync(CourseSearchDto searchModel)
        {
            var includeProperties = new Expression<Func<Course, object>>[]
            {
                c => c.Category,
                c => c.Instructor,
                c => c.Sections,
                c => c.Tags
            };

            var query = await _unitOfWork.GetAdminRepository<Course, Guid>().GetQueryAsync(includeProperties);

            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var term = searchModel.SearchTerm;
                query = query.Where(c =>
                    (c.Title != null && c.Title.Contains(term)) ||
                    (c.Description != null && c.Description.Contains(term)) ||
                    (c.ShortDescription != null && c.ShortDescription.Contains(term))
                );
            }
            if (searchModel.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == searchModel.CategoryId.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchModel.CategorySlug))
            {
                query = query.Where(c => c.Category.Slug.Equals(searchModel.CategorySlug));
            }
            if (searchModel.Level.HasValue)
            {
                query = query.Where(c => (int)c.Level == searchModel.Level.Value);
            }
            if (searchModel.TagId.HasValue)
            {
                query = query.Where(c => c.Tags.Any(t => t.Id == searchModel.TagId.Value));
            }
            if (!string.IsNullOrWhiteSpace(searchModel.TagSlug))
            {
                query = query.Where(c => c.Tags.Any(t => t.Slug.Equals(searchModel.TagSlug)));
            }

            if (!string.IsNullOrWhiteSpace(searchModel.OrderBy) && searchModel.OrderBy.Equals("Level", StringComparison.OrdinalIgnoreCase))
            {
                query = searchModel.IsDescending
                    ? query.OrderByDescending(c =>
                        c.Level.ToString() == "Beginner" ? 0 :
                        c.Level.ToString() == "Intermediate" ? 1 :
                        c.Level.ToString() == "Advanced" ? 2 : 99)
                    : query.OrderBy(c =>
                        c.Level.ToString() == "Beginner" ? 0 :
                        c.Level.ToString() == "Intermediate" ? 1 :
                        c.Level.ToString() == "Advanced" ? 2 : 99);
            }
            else
            {
                query = query.ApplySorting(searchModel.OrderBy, searchModel.IsDescending);
            }
            int totalCount = query.Count();
            query = query.ApplyPagination(searchModel.CurrentPage, searchModel.PageSize);

            var courses = query.AsEnumerable();

            var userIds = courses
                .Select(t => t.CreatedBy)
                .Union(courses.Where(t => t.LastModifiedBy != Guid.Empty).Select(t => t.LastModifiedBy))
                .ToList();

            var users = (await _unitOfWork.GetRepository<DomainUser, Guid>().GetQueryAsync())
                .Where(u => userIds.Contains(u.Id))
                .ToList();

            var courseAdminDtos = courses.Select(course =>
            {
                var dto = _mapper.Map<CourseAdminDto>(course);
                dto.CreatedByName = users.FirstOrDefault(u => u.Id == course.CreatedBy)?.FullName ?? string.Empty;
                dto.LastModifiedByName = course.LastModifiedBy != Guid.Empty
                    ? users.FirstOrDefault(u => u.Id == course.LastModifiedBy)?.FullName
                    : string.Empty;
                return dto;
            }).ToList();

            var metadata = new PagingMetadata
            {
                CurrentPage = searchModel.CurrentPage,
                PageSize = searchModel.PageSize,
                TotalCount = totalCount
            };

            var pagedResult = new PagedResult<CourseAdminDto>
            {
                Items = courseAdminDtos,
                Metadata = metadata
            };

            _logger.LogInformation($"Courses retrieved successfully with admin role");
            return ApiResponse<PagedResult<CourseAdminDto>>.SuccessResponse(
                pagedResult,
                "Courses retrieved successfully"
            );
        }
        #endregion
    }
}
