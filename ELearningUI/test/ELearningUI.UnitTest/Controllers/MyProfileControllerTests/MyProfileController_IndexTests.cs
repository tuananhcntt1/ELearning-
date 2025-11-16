using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs.Enums;
using WebApp.DTOs.User;
using WebApp.Interfaces;
using WebApp.MappingProfiles;
using WebApp.ViewModels.MyProfile;

namespace ELearningUI.UnitTest.Controllers.MyProfileControllerTests;

public class MyProfileController_IndexTests
{
    private readonly IMapper _mapper;

    public MyProfileController_IndexTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<CourseProfile>();
        });
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task Index_ShouldReturnViewWithCorrectModel()
    {
        // Arrange
        var mockClient = new Mock<IELearningApiClient>();

        var userId = Guid.NewGuid();
        var userName = "testuser";
        var email = "test@example.com";
        var fullName = "Test User";
        var dob = new DateTime(1990, 1, 1);
        var address = "123 Test St";
        var userDto = new UserDto(userId, userName, email, fullName, dob, address);
        mockClient.Setup(c => c.GetMyProfile()).ReturnsAsync(userDto);

        var dto1 = new CourseProgressDto
        {
            Id = Guid.NewGuid(),
            Title = "Course A",
            Slug = "course-a",
            CategoryId = Guid.NewGuid(),
            CategoryName = "Cat A",
            TotalLesson = 5,
            DurationInHours = 3,
            Level = CourseLevel.Beginner,
            LearningProgress = 20,
            Tags = new List<CourseTagDto>(),
            CreatedDate = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
        };
        var incomplete = new List<CourseProgressDto> { dto1 };
        mockClient.Setup(c => c.GetMyIncompleteCourses()).ReturnsAsync(incomplete);

        var dto2 = new CourseProgressDto
        {
            Id = Guid.NewGuid(),
            Title = "Course B",
            Slug = "course-b",
            CategoryId = Guid.NewGuid(),
            CategoryName = "Cat B",
            TotalLesson = 10,
            DurationInHours = 6,
            Level = CourseLevel.Intermediate,
            LearningProgress = 100,
            Tags = new List<CourseTagDto>(),
            CreatedDate = DateTime.UtcNow,
            CreatedBy = Guid.NewGuid(),
        };
        var completed = new List<CourseProgressDto> { dto2 };
        mockClient.Setup(c => c.GetMyCompletedCourses()).ReturnsAsync(completed);

        var controller = new MyProfileController(mockClient.Object, _mapper);

        // Act
        var result = await controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<MyProfileVm>(viewResult.Model);

        Assert.Equal(userId, model.Id);
        Assert.Equal(userName, model.Username);
        Assert.Equal(email, model.Email);
        Assert.Equal(fullName, model.FullName);
        Assert.Equal(dob, model.DateOfBirth);
        Assert.Equal(address, model.Address);

        Assert.Single(model.IncompleteCourses);
        Assert.Equal(dto1.Title, model.IncompleteCourses[0].Title);
        Assert.Equal(dto1.LearningProgress, model.IncompleteCourses[0].LearningProgress);

        Assert.Single(model.CompletedCourses);
        Assert.Equal(dto2.Title, model.CompletedCourses[0].Title);
        Assert.Equal(dto2.LearningProgress, model.CompletedCourses[0].LearningProgress);
    }

    [Fact]
    public async Task Index_WhenApiClientThrows_ShouldPropagateException()
    {
        // Arrange
        var mockClient = new Mock<IELearningApiClient>();
        mockClient.Setup(c => c.GetMyProfile()).ThrowsAsync(new InvalidOperationException("API failure"));

        var controller = new MyProfileController(mockClient.Object, _mapper);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => controller.Index());
    }
}
