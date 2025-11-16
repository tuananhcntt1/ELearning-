using AutoMapper;
using WebApp.DTOs.LessonMaterial;
using WebApp.ViewModels.LessonMaterial;

namespace WebApp.MappingProfiles
{
    public class LessonMaterialProfile : Profile
    {
        public LessonMaterialProfile()
        {
            CreateMap<LessonMaterialVm, LessonMaterialDto>().ReverseMap();
            CreateMap<CreateLessonMaterialVm, CreateLessonMaterialDto>().ReverseMap();
        }
    }
}
