using AutoMapper;
using WebApp.DTOs.Section;
using WebApp.ViewModels.Section;

namespace WebApp.MappingProfiles
{
    public class SectionProfile : Profile
    {
        public SectionProfile()
        {
            CreateMap<SectionDto, SectionVm>().ReverseMap();
            CreateMap<CreateSectionDto, CreateSectionVm>().ReverseMap();
            CreateMap<SectionDto, UpdateSectionVm>().ReverseMap();
            CreateMap<UpdateSectionDto, UpdateSectionVm>().ReverseMap();
            CreateMap<SectionQuizDto, SectionQuizVm>().ReverseMap();
            CreateMap<SectionLessonDto, SectionLessonVm>().ReverseMap();
        }
    }
}
