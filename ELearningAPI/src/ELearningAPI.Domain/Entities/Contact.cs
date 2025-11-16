using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Domain.Entities
{
    public class Contact : AuditableEntity<Guid>
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Subject { get; set; }
        public string Message { get; set; } = null!;

        public ContactStatus Status { get; set; } = ContactStatus.InProgress;

        // Navigation properties
        public Guid UserId { get; set; }
        public virtual DomainUser User { get; set; } = null!;
    }
}