using AutoMapper;
using ELearningAPI.Application.DTOs.Quiz;
using ELearningAPI.Application.DTOs.QuizAnswer;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class QuizProfile : Profile
    {
        public QuizProfile()
        {
            CreateMap<Quiz, QuizDto>();
            CreateMap<Quiz, CreateQuizDto>();
            CreateMap<Quiz, UpdateQuizDto>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Quiz, UpdateQuizWithDetailsDto>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<CreateQuizDto, Quiz>();
            CreateMap<UpdateQuizDto, Quiz>()
                .ForMember(
                    dest => dest.Title,
                    opt => opt.Condition(src => !string.IsNullOrEmpty(src.Title))
                )
                .ForMember(
                    dest => dest.Description,
                    opt => opt.Condition(src => src.Description != null)
                )
                .ForMember(
                    dest => dest.TimeLimit,
                    opt => opt.Condition(src => src.TimeLimit.HasValue)
                )
                .ForMember(
                    dest => dest.PassingScore,
                    opt => opt.Condition(src => src.PassingScore.HasValue)
                );
            CreateMap<UpdateQuizWithDetailsDto, Quiz>()
                .ForMember(
                    dest => dest.Title,
                    opt => opt.Condition(src => !string.IsNullOrEmpty(src.Title))
                )
                .ForMember(
                    dest => dest.Description,
                    opt => opt.Condition(src => src.Description != null)
                )
                .ForMember(
                    dest => dest.TimeLimit,
                    opt => opt.Condition(src => src.TimeLimit.HasValue)
                )
                .ForMember(
                    dest => dest.PassingScore,
                    opt => opt.Condition(src => src.PassingScore.HasValue)
                );
            CreateMap<CreateQuizWithDetailsDto, Quiz>()
                .ForMember(
                    dest => dest.TotalQuestion,
                    opt => opt.MapFrom(src => src.QuizQuestions.Count)
                )
                .ForMember(dest => dest.QuizQuestions, opt => opt.Ignore());

            CreateMap<CreateQuizQuestionForQuizDto, QuizQuestion>()
                .ForMember(dest => dest.QuizAnswers, opt => opt.Ignore());

            CreateMap<CreateQuizAnswerForQuestionDto, QuizAnswer>();
            CreateMap<UpdateQuizQuestionWithDetailsDto, QuizQuestion>()
                .ForMember(
                    dest => dest.Id,
                    opt =>
                        opt.MapFrom(src =>
                            !string.IsNullOrEmpty(src.Id) ? Guid.Parse(src.Id) : Guid.Empty
                        )
                )
                .ForMember(dest => dest.QuizAnswers, opt => opt.Ignore());

            CreateMap<UpdateQuizAnswerWithDetailsDto, QuizAnswer>();
        }
    }
}
