using WebApp.DTOs;
using WebApp.ViewModels.Course;

namespace WebApp.ViewModels.MyProfile
{
    public class MyProfileVm
    {
        public required Guid Id { get; set; }

        public required string Username { get; set; }

        public required string Email { get; set; }

        public string? FullName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public required List<CourseProgressVm> IncompleteCourses { get; set; }

        public required List<CourseProgressVm> CompletedCourses { get; set; }
    }
}
