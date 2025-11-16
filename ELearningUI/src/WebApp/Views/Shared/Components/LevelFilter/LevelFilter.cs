using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApp.DTOs.Enums;

namespace WebApp.Views.Shared.Components.LevelFilter
{
    public class LevelFilter : ViewComponent
    {
        public LevelFilter() { }

        public IViewComponentResult Invoke()
        {
            var selectedLevel = HttpContext.Request.Query["Level"].ToString();

            var levels = Enum.GetValues(typeof(CourseLevel))
                .Cast<CourseLevel>()
                .Select(l => new SelectListItem
                {
                    Value = ((int)l).ToString(),
                    Text = l.ToString(),
                    Selected = ((int)l).ToString() == selectedLevel,
                })
                .ToList();

            ViewData["SelectedLevel"] = selectedLevel;
            ViewData["Name"] = "Level";

            return View(levels);
        }
    }
}
