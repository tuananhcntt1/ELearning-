using AutoMapper;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class QuizQuestionProfile : Profile
    {
        public QuizQuestionProfile()
        {
            CreateMap<QuizQuestion, QuizQuestionDto>();
            CreateMap<QuizQuestion, UpdateQuizQuestionWithDetailsDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));
            CreateMap<CreateQuizQuestionDto, QuizQuestion>();
            CreateMap<UpdateQuizQuestionDto, QuizQuestion>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<UpdateQuizQuestionWithDetailsDto, QuizQuestion>()
                .ForMember(
                    dest => dest.Id,
                    opt =>
                        opt.MapFrom(src =>
                            !string.IsNullOrEmpty(src.Id) ? Guid.Parse(src.Id) : Guid.Empty
                        )
                )
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
