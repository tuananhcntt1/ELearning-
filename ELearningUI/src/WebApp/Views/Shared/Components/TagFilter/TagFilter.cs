using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Interfaces;
using WebApp.ViewModels.Tag;

namespace WebApp.Views.Shared.Components.TagFilter
{
    public class TagFilter : ViewComponent
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IMapper _mapper;

        public TagFilter(IELearningApiClient eLearningApiClient, IMapper mapper)
        {
            _eLearningApiClient = eLearningApiClient;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var selectedTag = HttpContext.Request.Query["TagSlug"].ToString();

            var tags = await _eLearningApiClient.GetTagList();
            var viewModel = _mapper.Map<List<TagVm>>(tags);

            ViewData["SelectedValue"] = selectedTag;
            ViewData["Name"] = "TagSlug";

            return View(viewModel);
        }
    }
}
