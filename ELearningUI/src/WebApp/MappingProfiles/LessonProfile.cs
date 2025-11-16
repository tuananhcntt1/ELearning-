using AutoMapper;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.LessonMaterial;
using WebApp.ViewModels.Lesson;
using WebApp.ViewModels.LessonMaterial;

namespace WebApp.MappingProfiles
{
    public class LessonProfile : Profile
    {
        public LessonProfile()
        {
            CreateMap<LessonDto, LessonVm>();
            CreateMap<LessonMaterialDto, LessonMaterialVm>();
            CreateMap<UserLessonProgressDto, UserLessonProgressVm>();
            CreateMap<CreateLessonDto, CreateLessonVm>().ReverseMap();
            CreateMap<LessonDto, UpdateLessonVm>().ReverseMap();
            CreateMap<UpdateLessonDto, UpdateLessonVm>().ReverseMap();
        }
    }
}
