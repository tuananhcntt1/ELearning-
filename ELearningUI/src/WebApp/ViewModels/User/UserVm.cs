using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.User
{
    public class UserVm
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }

        public string? Username { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? LastModified { get; set; }
        public Guid? LastModifiedBy { get; set; }

        public IList<string>? Roles { get; set; } = new List<string>();
    }
}
