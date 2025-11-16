using AutoMapper;
using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class LessonProfile : Profile
    {
        public LessonProfile()
        {
            CreateMap<CreateLessonDto, Lesson>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<UpdateLessonDto, Lesson>()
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
                    is nameof(Lesson.PreviousId)
                    or nameof(Lesson.NextId)) return;

                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });

            CreateMap<Lesson, LessonDto>()
                .ForMember(dest => dest.LessonMaterials, opt => opt.MapFrom(src => src.LessonMaterials))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
