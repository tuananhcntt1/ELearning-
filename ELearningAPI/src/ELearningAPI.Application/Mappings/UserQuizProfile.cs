using AutoMapper;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class UserQuizProfile : Profile
    {
        public UserQuizProfile()
        {
            CreateMap<UserQuiz, UserQuizDto>();

            CreateMap<CreateUserQuizDto, UserQuiz>()
                .ForMember(dest => dest.QuizId, opt => opt.MapFrom(src => src.QuizId))
                .ForMember(dest => dest.Score, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.CorrectAnswers, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.IsPassed, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.TimeSpentInSeconds, opt => opt.MapFrom(src => 0));

            CreateMap<UpdateUserQuizDto, UserQuiz>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // New mappings for quiz submission flow
            CreateMap<UserQuiz, UserQuizResultDto>()
                .ForMember(dest => dest.UserQuizId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TotalQuestions, opt => opt.Ignore())
                .ForMember(dest => dest.QuizQuestionResults, opt => opt.Ignore());

            CreateMap<UserQuiz, UserQuizResultWithProgressDto>()
                .ForMember(dest => dest.UserQuizId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TotalQuestions, opt => opt.Ignore())
                .ForMember(dest => dest.QuizQuestionResults, opt => opt.Ignore())
                .ForMember(dest => dest.LearningProgress, opt => opt.Ignore());

        }
    }
}
