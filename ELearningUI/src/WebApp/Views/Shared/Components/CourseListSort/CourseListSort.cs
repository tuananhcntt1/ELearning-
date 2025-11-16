using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Views.Shared.Components.CourseListSort
{
    public class CourseListSort : ViewComponent
    {
        public CourseListSort() { }

        public IViewComponentResult Invoke()
        {
            var query = HttpContext.Request.Query;
            var orderBy = string.IsNullOrWhiteSpace(query["OrderBy"]) ? "CreatedDate" : query["OrderBy"].ToString();
            var isDescending = string.IsNullOrWhiteSpace(query["IsDescending"])
                ? "False"
                : query["IsDescending"].ToString();

            bool isDesc = bool.TryParse(isDescending, out var result) ? result : true;

            var sortOptions = new List<SelectListItem>
            {
                new()
                {
                    Value = "CreatedDate",
                    Text = "Newest",
                    Selected = orderBy == "CreatedDate",
                },
                new()
                {
                    Value = "Level",
                    Text = "Level",
                    Selected = orderBy == "Level",
                },
                new()
                {
                    Value = "DurationInHours",
                    Text = "Duration",
                    Selected = orderBy == "DurationInHours",
                },
            };

            ViewData["IsDesc"] = isDesc;
            ViewData["Name"] = "OrderBy";
            return View(sortOptions);
        }

    }
}
