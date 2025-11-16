using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class QuizQuestion : BaseEntity<Guid>
    {
        public Guid QuizId { get; set; }
        public string Question { get; set; } = null!;
        public int Points { get; set; }

        // Navigation properties
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();
        public virtual ICollection<UserQuizAnswer> UserQuizAnswers { get; set; } =
            new List<UserQuizAnswer>();
    }
}
