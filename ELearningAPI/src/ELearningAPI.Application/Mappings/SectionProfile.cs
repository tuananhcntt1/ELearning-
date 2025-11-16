using AutoMapper;
using ELearningAPI.Application.DTOs.Section;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class SectionProfile : Profile
    {
        public SectionProfile()
        {
            CreateMap<CreateSectionDto, Section>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UpdateSectionDto, Section>()
                .ForMember(dest => dest.PreviousId, opt =>
                {
                    opt.MapFrom(src => src.PreviousId);
                    opt.Condition((src, dest, srcMember) => true);
                })
                .ForMember(dest => dest.NextId, opt =>
                {
                    opt.MapFrom(src => src.NextId);
                    opt.Condition((src, dest, srcMember) => true);
                })
                .ForAllMembers(opts =>
                {
                    if (opts.DestinationMember.Name
                    is nameof(Section.PreviousId)
                    or nameof(Section.NextId)) return;

                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });

            CreateMap<Section, SectionDto>()
                .ForMember(dest => dest.Quiz, opt => opt.MapFrom(src => src.Quiz))
                .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Quiz, SectionQuizDto>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Lesson, SectionLessonDto>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
