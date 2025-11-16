using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.Category;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;

namespace WebApp.Controllers
{
    public class HomeController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public HomeController(IELearningApiClient eLearningApiClient, IMapper _mapper)
            : base(_mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index()
        {
            List<CategoryDto> categoriesDto = await _eLearningApiClient.GetCategoryList();
            var categoryViewModel = _mapper.Map<List<CategoryVm>>(categoriesDto);
            if(categoryViewModel.Count > 5)
            {
                categoryViewModel = categoryViewModel.Take(5).ToList();
                ViewBag.ShowMore = true;
            }

            return View(categoryViewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult NextCategoryPage(Guid categoryId)
        {
            return ViewComponent("CourseListByCategory", new { categoryId = categoryId });
        }
    }
}
