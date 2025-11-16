using AutoMapper;
using WebApp.DTOs.Category;
using WebApp.ViewModels.Category;

namespace WebApp.MappingProfiles
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<CategoryDto, CategoryVm>().ReverseMap();
            CreateMap<CategoryAdminDto, CategoryAdminVm>().ReverseMap();
        }
    }
}
