using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.DTOs.Tag;
using WebApp.Interfaces;
using WebApp.ViewModels.Tag;
using WebApp.Views.Shared.Components.TagFilter;

namespace ELearningUI.UnitTest.Controllers._Components
{
    public class TagFilterTests
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly TagFilter _component;

        public TagFilterTests()
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            _mapperMock = new Mock<IMapper>();
            _component = new TagFilter(_apiClientMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task InvokeAsync_WithTagSlugQuery_ShouldReturnExpectedViewResult()
        {
            // Arrange
            var tagDtos = new List<TagDto>
        {
            new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "Backend",
                Slug = "backend",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            },
            new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "Frontend",
                Slug = "frontend",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            }
        };

            var tagVms = new List<TagVm>
        {
            new TagVm
            {
                Id = tagDtos[0].Id,
                Name = tagDtos[0].Name,
                Slug = tagDtos[0].Slug,
                CreatedDate = tagDtos[0].CreatedDate,
                CreatedBy = tagDtos[0].CreatedBy,
                CreateName = "Admin"
            },
            new TagVm
            {
                Id = tagDtos[1].Id,
                Name = tagDtos[1].Name,
                Slug = tagDtos[1].Slug,
                CreatedDate = tagDtos[1].CreatedDate,
                CreatedBy = tagDtos[1].CreatedBy,
                CreateName = "Mod",
                ModifyName = "Editor"
            }
        };

            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(tagDtos);
            _mapperMock.Setup(x => x.Map<List<TagVm>>(tagDtos)).Returns(tagVms);

            var context = new DefaultHttpContext();
            context.Request.QueryString = new QueryString("?TagSlug=frontend");

            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = context,
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };

            // Act
            var result = await _component.InvokeAsync();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            Assert.Same(tagVms, viewResult.ViewData.Model);
            Assert.Equal("frontend", viewResult.ViewData["SelectedValue"]);
            Assert.Equal("TagSlug", viewResult.ViewData["Name"]);
        }

        [Fact]
        public async Task InvokeAsync_WithoutTagSlugQuery_ShouldSetSelectedValueToEmpty()
        {
            // Arrange
            var tagDtos = new List<TagDto>
        {
            new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "DevOps",
                Slug = "devops",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            }
        };

            var tagVms = new List<TagVm>
        {
            new TagVm
            {
                Id = tagDtos[0].Id,
                Name = tagDtos[0].Name,
                Slug = tagDtos[0].Slug,
                CreatedDate = tagDtos[0].CreatedDate,
                CreatedBy = tagDtos[0].CreatedBy,
                CreateName = "System"
            }
        };

            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(tagDtos);
            _mapperMock.Setup(x => x.Map<List<TagVm>>(tagDtos)).Returns(tagVms);

            var context = new DefaultHttpContext(); // no query string

            _component.ViewComponentContext = new ViewComponentContext
            {
                ViewContext = new ViewContext
                {
                    HttpContext = context,
                    ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                }
            };

            // Act
            var result = await _component.InvokeAsync();

            // Assert
            var viewResult = Assert.IsType<ViewViewComponentResult>(result);
            Assert.Same(tagVms, viewResult.ViewData.Model);
            Assert.Equal(string.Empty, viewResult.ViewData["SelectedValue"]);
            Assert.Equal("TagSlug", viewResult.ViewData["Name"]);
        }
    }
}
