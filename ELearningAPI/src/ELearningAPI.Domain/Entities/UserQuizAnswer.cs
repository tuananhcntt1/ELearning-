using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class UserQuizAnswer : BaseEntity<Guid>
    {
        public Guid UserQuizId { get; set; }
        public Guid QuizAnswerId { get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; }

        // Navigation properties
        public virtual UserQuiz UserQuiz { get; set; } = null!; 
        public virtual QuizAnswer QuizAnswer { get; set; } = null!;
    }
}
