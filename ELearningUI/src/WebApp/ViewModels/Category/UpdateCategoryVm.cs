using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp.DTOs.Category;

namespace WebApp.ViewModels.Category
{
    public class UpdateCategoryVm
    {
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = null!;
        public string? OriginalTitle { get; set; }
    }
}
