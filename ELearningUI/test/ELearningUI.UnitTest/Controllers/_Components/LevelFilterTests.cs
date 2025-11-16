using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Views.Shared.Components.LevelFilter;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class LevelFilterTests
    {
        private readonly LevelFilter _component;

        public LevelFilterTests()
        {
            _component = new LevelFilter();
        }

        [Fact]
        public void Invoke_WithValidLevelQuery_ShouldSelectMatchingLevel()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.QueryString = new QueryString("?Level=1"); // Intermediate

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

            Assert.Equal("1", viewResult.ViewData["SelectedLevel"]);
            Assert.Equal("Level", viewResult.ViewData["Name"]);

            var selectedItem = model.SingleOrDefault(i => i.Selected);
            Assert.NotNull(selectedItem);
            Assert.Equal("1", selectedItem.Value);
        }

        [Fact]
        public void Invoke_WithoutLevelQuery_ShouldSelectNone()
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

            Assert.Equal(string.Empty, viewResult.ViewData["SelectedLevel"]);
            Assert.Equal("Level", viewResult.ViewData["Name"]);

            Assert.All(model, item => Assert.False(item.Selected));
        }

        [Fact]
        public void Invoke_WithInvalidLevelQuery_ShouldSelectNone()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Request.QueryString = new QueryString("?Level=invalid");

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

            Assert.Equal("invalid", viewResult.ViewData["SelectedLevel"]);
            Assert.Equal("Level", viewResult.ViewData["Name"]);

            Assert.All(model, item => Assert.False(item.Selected));
        }
    }
}
