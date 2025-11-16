using AutoMapper;
using ELearningAPI.Application.DTOs.Dashboard;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ELearningAPI.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DashboardService> _logger;
        private readonly IMapper _mapper;
        public DashboardService(IUnitOfWork uow, ILogger<DashboardService> logger, IMapper mapper)
        {
            _unitOfWork = uow ?? throw new ArgumentNullException(nameof(uow));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<ApiResponse<DashboardDto>> GetDashboard()
        {
            var userRepo = _unitOfWork.GetRepository<DomainUser, Guid>();
            var courseRepo = _unitOfWork.GetRepository<Course, Guid>();
            var enrollmentRepo = _unitOfWork.GetRepository<UserCourse, Guid>();
            var quizRepo = _unitOfWork.GetRepository<Quiz, Guid>();
            var lessonRepo = _unitOfWork.GetRepository<Lesson, Guid>();

            var since = DateTime.Now.AddHours(-24);

            var totalUsers = await userRepo.CountAsync();
            var totalCourses = await courseRepo.CountAsync();
            var totalEnrollments = await enrollmentRepo.CountAsync();
            var totalQuizzes = await quizRepo.CountAsync();
            var totalLessons = await lessonRepo.CountAsync();
            var newEnrollmentsLast24h = await enrollmentRepo.CountAsync(e => e.EnrolledAt >= since);

            var courseQuery = (await courseRepo.GetQueryAsync(c => c.Category, c => c.UserCourses))
                .Where(c => c.Category != null && c.Category.IsDeleted == false);

            var top5NewestCourses = courseQuery
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .AsEnumerable();

            var top5CourseList = _mapper.Map<IEnumerable<DashboardCourseRecord>>(top5NewestCourses);

            var top5CourseChart = top5NewestCourses.Select(c =>
            {
                var totalEnrolled = c.UserCourses?.Count ?? 0;
                var courseCompleted = c.UserCourses?.Count(uc => uc.Status == UserCourseStatus.Completed) ?? 0;
                var courseInProgress = c.UserCourses?.Count(uc => uc.Status == UserCourseStatus.InProgress) ?? 0;

                return new DashboardCourseChart
                {
                    CourseTitle = c.Title,
                    TotalEnrolled = totalEnrolled,
                    CourseCompleted = courseCompleted,
                    CourseInProgress = courseInProgress
                };
            });

            var userQuery = await userRepo.GetQueryAsync();
            var monthlyUserCounts = userQuery
                .GroupBy(u => new { u.CreatedDate.Year, u.CreatedDate.Month })
                .Select(g => new DashboardMonthlyUserCountDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    UserCount = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            var courseLevelPie = (await courseRepo.GetQueryAsync())
               .GroupBy(c => c.Level)
               .Select(g => new DashboardCourseLevelPieDto
               {
                   Level = g.Key,
                   CourseCount = g.Count()
               })
               .OrderBy(x => x.Level)
               .ToList();

            var dto = new DashboardDto
            {
                TotalUsers = totalUsers,
                TotalCourses = totalCourses,
                TotalEnrollements = totalEnrollments,
                TotalQuizzes = totalQuizzes,
                TotalLessons = totalLessons,
                NewEnrollementsLast24h = newEnrollmentsLast24h,
                Top5NewestCoursesList = top5CourseList,
                Top5NewestCoursesChart = top5CourseChart,
                MonthlyUserCounts = monthlyUserCounts,
                CourseLevelPie = courseLevelPie
            };

            return ApiResponse<DashboardDto>.SuccessResponse(dto, "Get dashboard successfully");

        }
    }
}
