using AutoMapper;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class QuizAnswerProfile : Profile
    {
        public QuizAnswerProfile()
        {
            CreateMap<QuizAnswer, QuizAnswerDto>();
            CreateMap<QuizAnswer, UpdateQuizAnswerWithDetailsDto>();
            CreateMap<CreateQuizAnswerDto, QuizAnswer>();
            CreateMap<UpdateQuizAnswerDto, QuizAnswer>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<UpdateQuizAnswerWithDetailsDto, QuizAnswer>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
