using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs.QuizAnswer;
using WebApp.DTOs.QuizQuestion;
using WebApp.DTOs.UserQuiz;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizAnswer;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.Views.Shared.Components.CourseLearnQuiz
{

    public class CourseLearnQuizTaking : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CourseLearnQuizTaking(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(QuizTakingVm quizTakingVm)
        {
            try
            {
                ViewBag.TimeLimitMinute = quizTakingVm.TimeLimitMinute;
                ViewBag.UserQuizId = quizTakingVm.UserQuizId;
                var quizDetail = _mapper.Map<QuizVm>(await _eLearningApiClient.GetQuiz(quizTakingVm.QuizId));
                var questionVm = quizDetail.QuizQuestions;
                return View(questionVm);

            }
            catch(Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View();
            }
        }
    }
}
