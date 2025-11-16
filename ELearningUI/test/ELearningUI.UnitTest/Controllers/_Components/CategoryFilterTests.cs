using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.Category;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;
using WebApp.Views.Shared.Components.CategoryFilter;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class CategoryFilterTests
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly CategoryFilter _component;

        public CategoryFilterTests()
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            _mapperMock = new Mock<IMapper>();
            _component = new CategoryFilter(_apiClientMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task InvokeAsync_WithCategorySlugInQuery_ShouldReturnExpectedViewResult()
        {
            // Arrange
            var categoryDtos = new List<CategoryDto>
        {
            new CategoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Web Development",
                Slug = "web-dev",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            }
        };

            var categoryVms = new List<CategoryVm>
            {
                new CategoryVm
                {
                    Id = categoryDtos[0].Id,
                    Name = categoryDtos[0].Name,
                    Slug = categoryDtos[0].Slug,
                    CreatedDate = categoryDtos[0].CreatedDate,
                    CreatedBy = categoryDtos[0].CreatedBy
                }
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(categoryDtos);
            _mapperMock.Setup(x => x.Map<List<CategoryVm>>(categoryDtos)).Returns(categoryVms);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.QueryString = new QueryString("?CategorySlug=web-dev");
            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = httpContext
                }
            };

            // Act
            var result = await _component.InvokeAsync();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            Assert.Same(categoryVms, viewResult.ViewData!.Model);
            Assert.Equal("web-dev", viewResult.ViewData["SelectedValue"]);
            Assert.Equal("CategorySlug", viewResult.ViewData["Name"]);
        }

        [Fact]
        public async Task InvokeAsync_WithoutCategorySlugInQuery_ShouldReturnViewWithEmptySelectedValue()
        {
            // Arrange
            var categoryDtos = new List<CategoryDto>
        {
            new CategoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Mobile",
                Slug = "mobile",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            }
        };

            var categoryVms = new List<CategoryVm>
            {
                new CategoryVm
                {
                    Id = categoryDtos[0].Id,
                    Name = categoryDtos[0].Name,
                    Slug = categoryDtos[0].Slug,
                    CreatedDate = categoryDtos[0].CreatedDate,
                    CreatedBy = categoryDtos[0].CreatedBy
                }
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(categoryDtos);
            _mapperMock.Setup(x => x.Map<List<CategoryVm>>(categoryDtos)).Returns(categoryVms);

            var httpContext = new DefaultHttpContext(); // No query string
            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = httpContext
                }
            };

            // Act
            var result = await _component.InvokeAsync();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            Assert.Same(categoryVms, viewResult.ViewData!.Model);
            Assert.Equal(string.Empty, viewResult.ViewData["SelectedValue"]); // .ToString() on empty
            Assert.Equal("CategorySlug", viewResult.ViewData["Name"]);
        }
    }
}
