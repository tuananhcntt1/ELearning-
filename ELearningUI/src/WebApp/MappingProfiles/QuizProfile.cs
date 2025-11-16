using AutoMapper;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.QuizAnswer;
using WebApp.DTOs.QuizQuestion;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizAnswer;
using WebApp.ViewModels.QuizQuestion;

namespace WebApp.MappingProfiles
{
    public class QuizProfile : Profile
    {
        public QuizProfile()
        {
            CreateMap<QuizDto, QuizVm>();
            CreateMap<QuizQuestionDto, QuizQuestionVm>();
            CreateMap<QuizAnswerDto, QuizAnswerVm>();
            CreateMap<CreateQuizWithDetailsVm, CreateQuizWithDetailsDto>();
            CreateMap<CreateQuizQuestionForQuizVm, CreateQuizQuestionForQuizDto>();
            CreateMap<CreateQuizAnswerForQuestionVm, CreateQuizAnswerForQuestionDto>();
            CreateMap<QuizEditVm, QuizDto>().ReverseMap();
            CreateMap<QuizEditQuestionVm, QuizQuestionDto>().ReverseMap();
            CreateMap<QuizEditAnswerVm, QuizAnswerDto>().ReverseMap();

            CreateMap<QuizEditVm, UpdateQuizWithDetailsDto>();
            CreateMap<QuizEditQuestionVm, UpdateQuizQuestionWithDetailsDto>();
            CreateMap<QuizEditAnswerVm, UpdateQuizAnswerWithDetailsDto>();
        }
    }
}
