using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Domain.Entities
{
    public class UserCourse : BaseEntity<Guid>
    {
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int CompletedLesson { get; set; }

        public UserCourseStatus Status { get; set; } = UserCourseStatus.InProgress;

        // Navigation properties
        public virtual DomainUser User { get; set; } = null!;
        public virtual Course? Course { get; set; } = null!;
    }
}
