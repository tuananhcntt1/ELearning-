using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Common
{
    public abstract class AuditableEntity<T> : BaseEntity<T>
    {
        public DateTime CreatedDate { get; set; }
        public T CreatedBy { get; set; } = default!;
        public DateTime? LastModified { get; set; }
        public T? LastModifiedBy { get; set; }
    }
}
