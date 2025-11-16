using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Application.DTOs.Category
{
    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }
    }

    public class CategoryAdminDto : CategoryDto, ISoftDeletable
    {
        public string CreatedByName { get; set; } = null!;
        public string? LastModifiedByName { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
