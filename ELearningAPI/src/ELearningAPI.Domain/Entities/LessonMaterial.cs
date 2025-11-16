using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class LessonMaterial : AuditableEntity<Guid>
    {
        public Guid LessonId { get; set; }
        public string Title { get; set; } = null!;

        public string? Description { get; set; }
        public string? FileUrl { get; set; }
        public string? FileType { get; set; }

        // Navigation properties
        public virtual Lesson Lesson { get; set; } = null!;
    }
}
