using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class DomainUser : SoftDeletableEntity<Guid>
    {
        public string? FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<UserLessonProgress> UserLessonProgresses { get; set; } =
            new List<UserLessonProgress>();
        public virtual ICollection<UserQuiz> UserQuizzes { get; set; } = new List<UserQuiz>();
        public virtual ICollection<UserCourse> UserCourses { get; set; } = new List<UserCourse>();
        public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    }
}
