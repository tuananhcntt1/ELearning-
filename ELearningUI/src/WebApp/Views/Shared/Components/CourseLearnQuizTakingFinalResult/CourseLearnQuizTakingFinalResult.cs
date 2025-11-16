using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.QuizAnswer;
using WebApp.DTOs.QuizQuestion;
using WebApp.Interfaces;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.Views.Shared.Components.CourseLearnQuizTakingFinalResult
{

    public class CourseLearnQuizTakingFinalResult : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CourseLearnQuizTakingFinalResult(IELearningApiClient eLearningApiClient, IMapper mapper)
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
