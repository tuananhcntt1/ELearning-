using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;

namespace WebApp.Views.Shared.Components.CategoryFilter
{
    public class CategoryFilter : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public CategoryFilter(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var selectedCategory = HttpContext.Request.Query["CategorySlug"].ToString();

            var categories = await _eLearningApiClient.GetCategoryList();
            var viewModel = _mapper.Map<List<CategoryVm>>(categories);

            ViewData["SelectedValue"] = selectedCategory;
            ViewData["Name"] = "CategorySlug";

            return View(viewModel);
        }
    }
}
