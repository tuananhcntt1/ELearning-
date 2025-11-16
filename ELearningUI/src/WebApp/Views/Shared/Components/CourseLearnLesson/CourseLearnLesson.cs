using AutoMapper;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using WebApp.DTOs.Lesson;
using WebApp.Interfaces;
using WebApp.ViewModels.Lesson;

namespace WebApp.Views.Shared.Components.CourseLearnLesson
{
    public class CourseLearnLesson : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CourseLearnLesson(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid lessonId)
        {
            try
            {
                LessonDto dto = await _eLearningApiClient.GetLessonById(lessonId);
                var viewModel = _mapper.Map<LessonVm>(dto);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                //return View("ErrorView", ex);
                //return Content(ex.Message);
                //return new HtmlContentViewComponentResult(new HtmlString("<script>window.location.href = '/Home/Index';</script>"));
                return new HtmlContentViewComponentResult(new HtmlString($"<script defer>toastr.error('{ex.Message}');</script>"));
            }
        }
    }
}
