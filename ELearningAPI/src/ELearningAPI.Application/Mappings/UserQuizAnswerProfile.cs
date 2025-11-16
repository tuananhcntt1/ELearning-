using AutoMapper;
using ELearningAPI.Application.DTOs.UserQuizAnswer;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class UserQuizAnswerProfile : Profile
    {
        public UserQuizAnswerProfile()
        {
            CreateMap<UserQuizAnswer, UserQuizAnswerDto>();
            CreateMap<CreateUserQuizAnswerDto, UserQuizAnswer>();
            CreateMap<UpdateUserQuizAnswerDto, UserQuizAnswer>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}