using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class UserLessonProgress : BaseEntity<Guid>
    {
        public Guid UserId { get; set; }
        public Guid LessonId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int WatchTimeInSeconds { get; set; }

        // Navigation properties
        public virtual DomainUser User { get; set; } = null!;
        public virtual Lesson Lesson { get; set; } = null!;
    }
}
