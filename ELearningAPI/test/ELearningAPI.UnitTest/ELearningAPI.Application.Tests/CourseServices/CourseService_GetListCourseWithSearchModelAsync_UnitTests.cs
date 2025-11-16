using AutoMapper;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices
{
    public class CourseService_GetListCourseWithSearchModelAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILogger<CourseService>> _loggerMock = new();
        private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();

        private readonly Mock<IRepository<Course, Guid>> _courseRepoMock = new();

        private readonly CourseService _service;

        public CourseService_GetListCourseWithSearchModelAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<Course, Guid>())
                .Returns(_courseRepoMock.Object);
            _linkedListServiceMock.Setup(x => x.OrderByLinkedList(It.IsAny<IEnumerable<UserCourse>>(), It.IsAny<Func<UserCourse, Guid>>(), It.IsAny<Func<UserCourse, Guid?>>(), It.IsAny<Func<UserCourse, Guid?>>()))
                .Returns((IEnumerable<UserCourse> items, Func<UserCourse, Guid> getId, Func<UserCourse, Guid?> getPrev, Func<UserCourse, Guid?> getNext) => items.ToList());

            _service = new CourseService(
                _loggerMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _currentUserServiceMock.Object,
                _linkedListServiceMock.Object,
                _cacheServiceMock.Object
            );
        }

        [Fact]
        public async Task GetListCourseWithSearchModelAsync_WhenSearchTermIsProvided_ReturnsFilteredCourses()
        {
            // Arrange
            var courseList = new List<Course>
        {
            new() { Id = Guid.NewGuid(), Title = "ASP.NET Core", Description = "Web API", Category = new Category { IsDeleted = false } },
            new() { Id = Guid.NewGuid(), Title = "C# Basics", Description = "Beginner Course", Category = new Category { IsDeleted = false } },
        }.AsQueryable();

            var searchDto = new CourseSearchDto
            {
                SearchTerm = "ASP.NET",
                CurrentPage = 1,
                PageSize = 10
            };

            _courseRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courseList);

            _mapperMock.Setup(m => m.Map<List<CourseDto>>(It.IsAny<List<Course>>()))
                .Returns((List<Course> sourceCourses) =>
                    sourceCourses.Select(c => new CourseDto { Id = c.Id, Title = c.Title }).ToList());

            // Act
            var response = await _service.GetListCourseWithSearchModelAsync(searchDto);

            // Assert
            Assert.True(response.IsSuccess);
            Assert.Single(response.Data.Items);
            Assert.Contains("ASP.NET", response.Data.Items[0].Title);
        }

        [Fact]
        public async Task GetListCourseWithSearchModelAsync_WhenCategoryIdIsProvided_ReturnsFilteredCourses()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var courseList = new List<Course>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Course A",
                    CategoryId = categoryId,
                    Category = new Category { IsDeleted = false } // ensure not null
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Course B",
                    CategoryId = Guid.NewGuid(), // Different category
                    Category = new Category { IsDeleted = false }
                }
            }.AsQueryable();

            var searchDto = new CourseSearchDto { CategoryId = categoryId };

            _courseRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courseList);

            _mapperMock
                .Setup(m => m.Map<List<CourseDto>>(It.IsAny<List<Course>>()))
                .Returns((List<Course> sourceCourses) =>
                    sourceCourses.Select(c => new CourseDto { Id = c.Id, Title = c.Title }).ToList());

            // Act
            var result = await _service.GetListCourseWithSearchModelAsync(searchDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data.Items);
            Assert.Equal("Course A", result.Data.Items[0].Title);
        }

        [Fact]
        public async Task GetListCourseWithSearchModelAsync_WhenTagIdIsProvided_ReturnsFilteredCourses()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            var courseList = new List<Course>
            {
                new() { Id = Guid.NewGuid(), Title = "Course with Tag", Category = new Category { IsDeleted = false }, Tags = new List<Tag> { new Tag { Id = tagId } } },
                new() { Id = Guid.NewGuid(), Title = "Course without Tag",Category = new Category { IsDeleted = false }, Tags = new List<Tag>() }
            }.AsQueryable();

            var searchDto = new CourseSearchDto { TagId = tagId };

            _courseRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courseList);

            _mapperMock.Setup(m => m.Map<List<CourseDto>>(It.IsAny<List<Course>>()))
                .Returns((List<Course> sourceCourses) =>
                    sourceCourses.Select(c => new CourseDto { Id = c.Id, Title = c.Title }).ToList());

            // Act
            var result = await _service.GetListCourseWithSearchModelAsync(searchDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data.Items);
            Assert.Equal("Course with Tag", result.Data.Items[0].Title);
        }

        [Fact]
        public async Task GetListCourseWithSearchModelAsync_WhenPaginationIsApplied_ReturnsCorrectPage()
        {
            // Arrange
            var courseList = Enumerable.Range(1, 20).Select(i =>
                new Course { Id = Guid.NewGuid(), Title = $"Course {i}", Category = new Category { IsDeleted = false } }).AsQueryable();

            var searchDto = new CourseSearchDto
            {
                CurrentPage = 2,
                PageSize = 5
            };

            _courseRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courseList);

            _mapperMock.Setup(m => m.Map<List<CourseDto>>(It.IsAny<List<Course>>()))
                .Returns((List<Course> sourceCourses) =>
                    sourceCourses.Select(c => new CourseDto { Id = c.Id, Title = c.Title }).ToList());

            // Act
            var result = await _service.GetListCourseWithSearchModelAsync(searchDto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(5, result.Data.Items.Count);
            Assert.Equal(2, result.Data.Metadata.CurrentPage);
            Assert.Equal(20, result.Data.Metadata.TotalCount);
        }

        [Fact]
        public async Task GetListCourseWithSearchModelAsync_WhenSortedDescendingByTitle_ReturnsOrderedCourses()
        {
            // Arrange
            var courseList = new List<Course>
            {
                new() { Id = Guid.NewGuid(), Title = "B Course",Category = new Category { IsDeleted = false } },
                new() { Id = Guid.NewGuid(), Title = "A Course",Category = new Category { IsDeleted = false } },
                new() { Id = Guid.NewGuid(), Title = "C Course",Category = new Category { IsDeleted = false } }
            }.AsQueryable();

            var searchDto = new CourseSearchDto
            {
                OrderBy = nameof(Course.Title),
                IsDescending = true
            };

            _courseRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courseList);

            _mapperMock.Setup(m => m.Map<List<CourseDto>>(It.IsAny<List<Course>>()))
                .Returns((List<Course> sourceCourses) =>
                    sourceCourses.Select(c => new CourseDto { Id = c.Id, Title = c.Title }).ToList());

            // Act
            var result = await _service.GetListCourseWithSearchModelAsync(searchDto);

            // Assert
            Assert.True(result.IsSuccess);
            var titles = result.Data.Items.Select(i => i.Title).ToList();
            Assert.Equal(new List<string> { "C Course", "B Course", "A Course" }, titles);
        }
    }
}
