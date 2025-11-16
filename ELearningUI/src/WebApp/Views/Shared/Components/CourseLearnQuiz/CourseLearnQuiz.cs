using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.Views.Shared.Components.CourseLearnQuiz
{
    public class CourseLearnQuiz : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CourseLearnQuiz(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid quizId)
        {
            // check if the quiz is already started by the user
            var userQuizDetail = _mapper.Map<List<UserQuizVm>>( await _eLearningApiClient.GetLatestUserQuiz(quizId));
            var latestUserQuiz = userQuizDetail.FirstOrDefault();
            if (latestUserQuiz != null && latestUserQuiz.CompletedAt == null)
            {
                ViewBag.UserQuizId = latestUserQuiz.Id;
            }

            var quizDetail = _mapper.Map<QuizVm>(await _eLearningApiClient.GetQuiz(quizId));
            return View(quizDetail);
        }
    }
}
