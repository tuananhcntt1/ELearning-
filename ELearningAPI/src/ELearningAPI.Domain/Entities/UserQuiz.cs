using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class UserQuiz : BaseEntity<Guid>
    {
        public Guid UserId { get; set; }
        public Guid QuizId { get; set; }
        public int Score { get; set; }
        public int CorrectAnswers { get; set; }

        public bool IsPassed { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int TimeSpentInSeconds { get; set; }

        // Navigation properties
        public virtual DomainUser User { get; set; } = null!;
        public virtual Quiz Quiz { get; set; } = null!;
        public virtual ICollection<UserQuizAnswer> UserQuizAnswers { get; set; } = new List<UserQuizAnswer>();
    }

}
