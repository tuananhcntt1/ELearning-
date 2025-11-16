using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Views.Shared.Components.CourseListSort;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CourseListSortTests
    {
        private readonly CourseListSort _component;

        public CourseListSortTests()
        {
            _component = new CourseListSort();
        }

        [Fact]
        public void Invoke_WithOrderByAndValidIsDescending_ShouldReturnExpectedView()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.QueryString = new QueryString("?OrderBy=Level&IsDescending=true");

            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = context,
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };

            // Act
            var result = _component.Invoke();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<List<SelectListItem>>(viewResult.ViewData.Model);

            Assert.True(model.First(x => x.Value == "Level").Selected);
            Assert.True((bool)viewResult.ViewData["IsDesc"]);
            Assert.Equal("OrderBy", viewResult.ViewData["Name"]);
        }

        [Fact]
        public void Invoke_WithoutOrderByAndIsDescending_ShouldDefaultValues()
        {
            // Arrange
            var context = new DefaultHttpContext(); // No query string

            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = context,
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };

            // Act
            var result = _component.Invoke();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<List<SelectListItem>>(viewResult.ViewData.Model);

            Assert.True(model.First(x => x.Value == "CreatedDate").Selected);
            Assert.False((bool)viewResult.ViewData["IsDesc"]);
            Assert.Equal("OrderBy", viewResult.ViewData["Name"]);
        }

        [Fact]
        public void Invoke_WithInvalidIsDescending_ShouldFallbackToTrue()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.QueryString = new QueryString("?OrderBy=DurationInHours&IsDescending=invalid");

            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = context,
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };

            // Act
            var result = _component.Invoke();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            var model = Assert.IsAssignableFrom<List<SelectListItem>>(viewResult.ViewData.Model);

            Assert.True(model.First(x => x.Value == "DurationInHours").Selected);
            Assert.True((bool)viewResult.ViewData["IsDesc"]); // fallback to true
            Assert.Equal("OrderBy", viewResult.ViewData["Name"]);
        }
    }

}
