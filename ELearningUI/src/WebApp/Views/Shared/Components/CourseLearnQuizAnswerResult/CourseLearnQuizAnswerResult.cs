using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.QuizAnswer;
using WebApp.DTOs.QuizQuestion;
using WebApp.DTOs.UserQuiz;
using WebApp.DTOs.UserQuizAnswer;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.Views.Shared.Components.CourseLearnQuizAnswerResult
{
    public class CourseLearnQuizAnswerResult : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CourseLearnQuizAnswerResult(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid userQuizId)
        {
            var userQuizResultDto = await _eLearningApiClient.GetUserQuizResult(userQuizId);

            var userQuizResultViewModel = _mapper.Map<UserQuizResultVm>(userQuizResultDto);
            return View(userQuizResultViewModel);
        }
    }
}
