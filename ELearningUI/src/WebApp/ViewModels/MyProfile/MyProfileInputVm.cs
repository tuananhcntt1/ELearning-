using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels.MyProfile
{
    public class MyProfileInputVm
    {
        public required string Username { get; set; }

        public required string Email { get; set; }

        [MaxLength(50)]
        public string? FullName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }
    }
}
