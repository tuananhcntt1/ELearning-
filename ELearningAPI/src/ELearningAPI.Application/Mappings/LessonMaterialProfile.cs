using AutoMapper;
using ELearningAPI.Application.DTOs.LessonMaterial;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class LessonMaterialProfile : Profile
    {
        public LessonMaterialProfile()
        {
            CreateMap<LessonMaterial, LessonMaterialDto>()
                .ForMember(dest => dest.FileUrl, opt => opt.MapFrom(src => src.FileUrl))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ReverseMap();
            CreateMap<CreateLessonMaterialDto, LessonMaterial>();
        }
    }
}
