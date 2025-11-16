using AutoMapper;
using WebApp.DTOs.UserQuiz;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.MappingProfiles
{
    public class UserQuizProfile : Profile
    {
        public UserQuizProfile()
        {
            CreateMap<UserQuizSubmissionDto, UserQuizSubmissionVm>().ReverseMap();
            CreateMap<QuizAnswerSubmissionDto, QuizAnswerSubmissionVm>().ReverseMap();
            CreateMap<UserQuizResultDto, UserQuizResultVm>().ReverseMap();
            CreateMap<QuizQuestionResultDto, QuizQuestionResultVm>().ReverseMap();
            CreateMap<QuizAnswerResultDto, QuizAnswerResultVm>().ReverseMap();
            CreateMap<UserQuizDto, UserQuizVm>();
        }
    }
}
