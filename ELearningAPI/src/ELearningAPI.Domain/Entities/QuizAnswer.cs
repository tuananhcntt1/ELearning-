using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class QuizAnswer : BaseEntity<Guid>
    {
        public Guid QuestionId { get; set; }
        public string AnswerText { get; set; } = null!;
        public bool IsCorrect { get; set; }

        // Navigation properties
        public virtual QuizQuestion QuizQuestion { get; set; } = null!;
        public virtual ICollection<UserQuizAnswer> UserQuizAnswers { get; set; } = new List<UserQuizAnswer>();
    }
}
