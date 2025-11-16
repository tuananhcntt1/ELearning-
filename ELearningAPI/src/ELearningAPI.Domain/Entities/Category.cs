using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Entities
{
    public class Category : SoftDeletableEntity<Guid>
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;

        // Navigation properties
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
