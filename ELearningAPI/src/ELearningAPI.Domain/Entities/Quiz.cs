using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Entities
{
    public class Quiz : AuditableEntity<Guid>
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int TimeLimit { get; set; }
        public int TotalQuestion { get; set; }
        public int PassingScore { get; set; }
        public Guid SectionId { get; set; }

        // Navigation properties
        public virtual Section? Section { get; set; }
        public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
        public virtual ICollection<UserQuiz> UserQuizzes { get; set; } = new List<UserQuiz>();
    }
}
