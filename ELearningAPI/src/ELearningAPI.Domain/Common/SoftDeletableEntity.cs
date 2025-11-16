using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Common
{
    public abstract class SoftDeletableEntity<T> : AuditableEntity<T>, ISoftDeletable
    {
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public void Delete()
        {
            if (!IsDeleted)
            {
                IsDeleted = true;
                DeletedAt = DateTime.UtcNow;
            }
        }

        public void Restore()
        {
            if (IsDeleted)
            {
                IsDeleted = false;
            }
        }
    }
}
