using AutoMapper;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices;

public class CourseService_CreateAsync
{
    private readonly Mock<ILogger<CourseService>> _loggerMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
    private readonly Mock<ICacheService> _cacheServiceMock = new();

    private readonly CourseService _courseService;

    public CourseService_CreateAsync()
    {
        _courseService = new CourseService(
            _loggerMock.Object,
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _currentUserServiceMock.Object,
            _linkedListServiceMock.Object,
            _cacheServiceMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_ValidInput_CreateCourseSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserServiceMock .Setup(s =>s.UserId).Returns(userId);

        var createDto = new CreateCourseDto
        {
            Title = "Test course",
            TagIds = new HashSet<Guid> { Guid.NewGuid() },
            Sections = new List<CreateCourseSectionDto>
            {
                new CreateCourseSectionDto
                {
                    Name = "Section 1",
                    Lessons = new List<CreateCourseSectionLessonDto>()
                    {
                        new CreateCourseSectionLessonDto
                        {
                            Title = "Lesson 1 Sect 1",
                            Description = "Desc",
                            Content = "Content",
                            DurationInMinutes = 55,
                            VideoUrl = "https://example.com"
                        }
                    }
                }

            }
        };

        var courseEntity = new Course
        {
            Id = Guid.NewGuid(),
            Title = createDto.Title,
            Sections = new List<Section>(),
            Tags = new List<Tag>(),
            InstructorId = userId
        };

        var tagId = createDto.TagIds.FirstOrDefault();
        var tag = new Tag { Id = createDto.TagIds.First(), Name = "Tag1" };

        var tagRepoMock =  new Mock<IRepository<Tag,Guid>>();
        tagRepoMock.Setup(r => r.GetQueryAsync())
            .ReturnsAsync(new List<Tag> { tag }.AsQueryable());

        tagRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Tag>()))
            .Returns(Task.CompletedTask);
        var courseRepoMock = new Mock<IRepository<Course, Guid>>();
        courseRepoMock.Setup(r => r.AddAsync(It.IsAny<Course>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.GetRepository<Tag, Guid>()).Returns(tagRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>()).Returns(courseRepoMock.Object);

        _unitOfWorkMock.Setup(u => u.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.CommitTransactionAsync()).Returns(Task.CompletedTask);

        _mapperMock.Setup(m => m.Map<Course>(createDto)).Returns(courseEntity);
        _mapperMock.Setup(m => m.Map<CourseDto>(It.IsAny<Course>())).Returns(new CourseDto { Id = courseEntity.Id, Title = courseEntity.Title });

        // Act
        var result = await _courseService.CreateAsync(createDto);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.Created, result.StatusCode);
        Assert.Equal("Course created successfully.", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(courseEntity.Title, result.Data.Title);

        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Once);
        courseRepoMock.Verify(r => r.AddAsync(It.IsAny<Course>()), Times.Once);
    }

    [Fact] 
    public async Task CreateAsync_NullUser_UnauthorizedExceptionThrown()
    {
        // Arrange
        var createDto = new CreateCourseDto
        {
            Title = "Unauthorized Course",
            TagIds = new HashSet<Guid>(),
            Sections = new List<CreateCourseSectionDto>()
        };

        // Simulate unauthenticated user
        _currentUserServiceMock.Setup(s => s.UserId).Returns((Guid?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _courseService.CreateAsync(createDto));

        Assert.Equal("User is not authenticated", exception.Message);

        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(), Times.Never);
    }
}
