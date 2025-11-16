using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CoursesController_GetCourseListPartialTests
{
    private readonly Mock<IELearningApiClient> _mockApiClient;
    private readonly Mock<IMapper> _mockMapper;
    private readonly CoursesController _controller;

    public CoursesController_GetCourseListPartialTests()
    {
        _mockApiClient = new Mock<IELearningApiClient>();
        _mockMapper = new Mock<IMapper>();
        _controller = new CoursesController(_mockApiClient.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task GetCourseListPartial_ReturnsPartialViewWithMappedModel()
    {
        // Arrange
        var query = new CourseListQueryDto { CurrentPage = 2, PageSize = 5 };
        var apiResult = new PagedResult<CourseDto>
        {
            Items = new List<CourseDto>
            {
                new CourseDto(),
                new CourseDto()
            },
            Metadata = new PagingMetadata
            {
                CurrentPage = 2,
                PageSize = 5,
                TotalCount = 10,
                TotalPages = 2,
                HasNext = true,
                HasPrevious = true
            }
        };

        var viewModel = new PagedResult<CourseVm>
        {
            Items = new List<CourseVm>
            {
                new CourseVm(),
                new CourseVm()
            },
            Metadata = new PagingMetadata
            {
                CurrentPage = apiResult.Metadata.CurrentPage,
                PageSize = apiResult.Metadata.PageSize,
                TotalCount = apiResult.Metadata.TotalCount,
                TotalPages = apiResult.Metadata.TotalPages,
                HasNext = apiResult.Metadata.HasNext,
                HasPrevious = apiResult.Metadata.HasPrevious
            }
        };

        _mockApiClient.Setup(x => x.GetCourseList(query)).ReturnsAsync(apiResult);
        _mockMapper.Setup(m => m.Map<PagedResult<CourseVm>>(apiResult)).Returns(viewModel);

        // Act
        var result = await _controller.GetCourseListPartial(query);

        // Assert
        var partial = Assert.IsType<PartialViewResult>(result);
        Assert.Equal("Partials/Grids/_CourseListPartial", partial.ViewName);
        Assert.Same(viewModel, partial.Model);

        _mockApiClient.Verify(x => x.GetCourseList(query), Times.Once);
        _mockMapper.Verify(m => m.Map<PagedResult<CourseVm>>(apiResult), Times.Once);
    }

    [Fact]
    public async Task GetCourseListPartial_WhenApiThrows_PropagatesException()
    {
        // Arrange
        var query = new CourseListQueryDto { CurrentPage = 1, PageSize = 10 };
        _mockApiClient.Setup(x => x.GetCourseList(query)).ThrowsAsync(new HttpRequestException("API failure"));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => _controller.GetCourseListPartial(query));
    }
}
