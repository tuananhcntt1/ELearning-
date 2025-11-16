using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.Course;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;

namespace WebApp.Views.Shared.Components.CourseListByCategory
{
    public class CourseListByCategory : ViewComponent
    {
        private readonly IMapper _mapper;
        private readonly IELearningApiClient _eLearningApiClient;

        public CourseListByCategory(IMapper mapper, IELearningApiClient eLearningApiClient)
        {
            _mapper = mapper;
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IViewComponentResult> InvokeAsync(Guid categoryId)
        {
            CourseListQueryDto query = new CourseListQueryDto() { CategoryId = categoryId };
            var courseResult = await _eLearningApiClient.GetCourseList(query);
            var coursesDto = courseResult.Items;
            var coursesVm = _mapper.Map<List<CourseVm>>(coursesDto);
            return View(coursesVm);
        }
    }
}
