using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollements { get; set; }
        public int TotalQuizzes { get; set; }
        public int TotalLessons { get; set; }
        public int NewEnrollementsLast24h { get; set; }

        public IEnumerable<DashboardCourseRecord> Top5NewestCoursesList { get; set; } = [];
        public IEnumerable<DashboardCourseChart> Top5NewestCoursesChart { get; set; } = [];
        public IEnumerable<DashboardMonthlyUserCountDto> MonthlyUserCounts { get; set; } = [];
        public IEnumerable<DashboardCourseLevelPieDto> CourseLevelPie { get; set; } = [];

    }

    public record DashboardCourseRecord
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public int DurationInHours { get; set; }
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;
    }

    public record DashboardCourseChart
    {
        public string CourseTitle { get; set; } = null!;
        public int TotalEnrolled { get; set; } = 0;
        public int CourseCompleted { get; set; } = 0;
        public int CourseInProgress { get; set; } = 0;
    }

    public record DashboardMonthlyUserCountDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int UserCount { get; set; }
    }

    public record DashboardCourseLevelPieDto
    {
        public CourseLevel Level { get; set; }
        public int CourseCount { get; set; }
    }
}
