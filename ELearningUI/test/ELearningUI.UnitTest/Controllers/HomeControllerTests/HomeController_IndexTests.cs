using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using WebApp.Controllers;
using WebApp.DTOs.Category;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;
using Xunit;

namespace ELearningUI.UnitTest.Controllers.HomeControllerTests
{
    public class HomeController_IndexTests : ControllerTestBase<HomeController>
    {
        private readonly Mock<IELearningApiClient> _mockApiClient;

        public HomeController_IndexTests()
            : base(mapper =>
            {
                var mockApi = new Mock<IELearningApiClient>();
                var controller = new HomeController(mockApi.Object, mapper)
                {
                    TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object)
                };
                return controller;
            })
        {
            _mockApiClient = new Mock<IELearningApiClient>();
            Controller = new HomeController(_mockApiClient.Object, Mapper)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object)
            };
        }

        [Fact]
        public async Task Index_ReturnsViewWithCategoryViewModelList()
        {
            // Arrange
            var dtoList = new List<CategoryDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Design", Slug = "design", CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() },
                new() { Id = Guid.NewGuid(), Name = "Dev", Slug = "dev", CreatedDate = DateTime.UtcNow, CreatedBy = Guid.NewGuid() }
            };

            _mockApiClient.Setup(x => x.GetCategoryList())
                          .ReturnsAsync(dtoList);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<CategoryVm>>(viewResult.Model);

            Assert.Equal(2, model.Count);
            Assert.Equal("Design", model[0].Name);
        }

        [Fact(DisplayName = "Index returns View with empty list")]
        public async Task Index_WhenApiReturnsEmpty_ReturnsEmptyList()
        {
            _mockApiClient.Setup(x => x.GetCategoryList())
                          .ReturnsAsync(new List<CategoryDto>());

            var result = await Controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<CategoryVm>>(viewResult.Model);

            Assert.Empty(model);
        }

        [Fact(DisplayName = "Index throws if API fails")]
        public async Task Index_WhenApiThrows_Throws()
        {
            _mockApiClient.Setup(x => x.GetCategoryList())
                          .ThrowsAsync(new Exception("API failure"));

            await Assert.ThrowsAsync<Exception>(() => Controller.Index());
        }

        [Fact(DisplayName = "Index trims category list and sets ViewBag.ShowMore when count > 5")]
        public async Task Index_WhenMoreThanFiveCategories_TrimsListAndSetsViewBag()
        {
            // Arrange
            var dtoList = Enumerable.Range(1, 6).Select(i => new CategoryDto
            {
                Id = Guid.NewGuid(),
                Name = $"Category {i}",
                Slug = $"category-{i}",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            }).ToList();

            _mockApiClient.Setup(x => x.GetCategoryList())
                          .ReturnsAsync(dtoList);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<CategoryVm>>(viewResult.Model);

            Assert.Equal(5, model.Count); // Trimmed
            Assert.True((bool)Controller.ViewBag.ShowMore);
        }

    }
}
