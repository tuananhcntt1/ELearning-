using System.Linq.Expressions;
using AutoMapper;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Interfaces.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CourseServices
{
    public class CourseService_AdminGetSearchAsync_UnitTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<ILogger<CourseService>> _loggerMock = new();
        private readonly Mock<ILinkedListService> _linkedListServiceMock = new();
        private readonly Mock<IRepository<DomainUser, Guid>> _userRepoMock = new();
        private readonly Mock<IAdminRepository<Course, Guid>> _adminRepoMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();

        private readonly CourseService _service;

        public CourseService_AdminGetSearchAsync_UnitTests()
        {
            _unitOfWorkMock.Setup(u => u.GetRepository<DomainUser, Guid>())
                .Returns(_userRepoMock.Object);
            _unitOfWorkMock.Setup(u => u.GetAdminRepository<Course, Guid>())
                .Returns(_adminRepoMock.Object);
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

        private List<Course> GetMockCourses()
        {
            var cat1 = new Category { Id = Guid.NewGuid(), Name = "Cat1", Slug = "cat1" };
            var cat2 = new Category { Id = Guid.NewGuid(), Name = "Cat2", Slug = "cat2" };
            var tag1 = new Tag { Id = Guid.NewGuid(), Name = "Tag1", Slug = "tag1" };
            var tag2 = new Tag { Id = Guid.NewGuid(), Name = "Tag2", Slug = "tag2" };
            var user1 = Guid.NewGuid();
            var user2 = Guid.NewGuid();
            var user3 = Guid.NewGuid();

            return new List<Course>
                {
                    new Course
                    {
                        Id = Guid.NewGuid(),
                        Title = "Beginner Course",
                        Description = "Desc1",
                        CreatedBy = user1,
                        LastModifiedBy = user2,
                        Category = cat1,
                        CategoryId = cat1.Id,
                        Level = CourseLevel.Beginner,
                        Tags = new List<Tag> { tag1 },
                        Sections = new List<Section>()
                    },
                    new Course
                    {
                        Id = Guid.NewGuid(),
                        Title = "Intermediate Course",
                        Description = "Desc2",
                        CreatedBy = user2,
                        LastModifiedBy = user3,
                        Category = cat2,
                        CategoryId = cat2.Id,
                        Level = CourseLevel.Intermediate,
                        Tags = new List<Tag> { tag2 },
                        Sections = new List<Section>()
                    },
                    new Course
                    {
                        Id = Guid.NewGuid(),
                        Title = "Advanced Course",
                        Description = "Desc3",
                        CreatedBy = user3,
                        LastModifiedBy = Guid.Empty,
                        Category = cat1,
                        CategoryId = cat1.Id,
                        Level = CourseLevel.Advanced,
                        Tags = new List<Tag>(),
                        Sections = new List<Section>()
                    }
                };
        }

        private List<DomainUser> GetMockUsers(List<Course> courses)
        {
            var userIds = courses.Select(c => c.CreatedBy)
                .Union(courses.Where(c => c.LastModifiedBy != Guid.Empty).Select(c => c.LastModifiedBy))
                .Distinct()
                .ToList();

            return userIds.Select((id, idx) => new DomainUser { Id = id, FullName = $"User{idx + 1}" }).ToList();
        }

        [Fact]
        public async Task AdminGetSearchAsync_MultipleRecordsExist_ReturnsAllCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto
                    {
                        Id = course.Id,
                        Title = course.Title,
                        CreatedBy = course.CreatedBy,
                        LastModifiedBy = course.LastModifiedBy
                    });
            }

            var search = new CourseSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().HaveCount(3);
            result.Data.Items.Select(x => x.Title).Should().Contain("Beginner Course");
            result.Data.Items.Select(x => x.Title).Should().Contain("Intermediate Course");
            result.Data.Items.Select(x => x.Title).Should().Contain("Advanced Course");
        }

        [Fact]
        public async Task AdminGetSearchAsync_FilterByCategoryId_ReturnsMatchingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);
            var filterCategoryId = courses[0].CategoryId;

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { CategoryId = filterCategoryId, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().OnlyContain(x => x.Title.Contains("Beginner") || x.Title.Contains("Advanced"));
        }

        [Fact]
        public async Task AdminGetSearchAsync_FilterByCategorySlug_ReturnsMatchingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);
            var filterCategorySlug = courses[1].Category.Slug;

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { CategorySlug = filterCategorySlug, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().OnlyContain(x => x.Title.Contains("Intermediate"));
        }

        [Fact]
        public async Task AdminGetSearchAsync_FilterByLevel_ReturnsMatchingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { Level = (int)CourseLevel.Advanced, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().OnlyContain(x => x.Title.Contains("Advanced"));
        }

        [Fact]
        public async Task AdminGetSearchAsync_FilterByTagId_ReturnsMatchingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);
            var tagId = courses[0].Tags.First().Id;

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { TagId = tagId, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().OnlyContain(x => x.Title.Contains("Beginner"));
        }

        [Fact]
        public async Task AdminGetSearchAsync_FilterByTagSlug_ReturnsMatchingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);
            var tagSlug = courses[1].Tags.First().Slug;

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { TagSlug = tagSlug, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().OnlyContain(x => x.Title.Contains("Intermediate"));
        }

        [Fact]
        public async Task AdminGetSearchAsync_SortByLevelDescending_ReturnsCoursesInExpectedOrder()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { OrderBy = "Level", IsDescending = true, CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            // Advanced should come first, then Intermediate, then Beginner
            var titles = result.Data!.Items.Select(x => x.Title).ToList();
            titles.Should().ContainInOrder("Advanced Course", "Intermediate Course", "Beginner Course");
        }

        [Fact]
        public async Task AdminGetSearchAsync_PaginationSecondPage_ReturnsRemainingCourses()
        {
            // Arrange
            var courses = GetMockCourses();
            var users = GetMockUsers(courses);

            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(courses.AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(users.AsQueryable());

            foreach (var course in courses)
            {
                _mapperMock.Setup(m => m.Map<CourseAdminDto>(course))
                    .Returns(new CourseAdminDto { Id = course.Id, Title = course.Title });
            }

            var search = new CourseSearchDto { CurrentPage = 2, PageSize = 2 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Count.Should().Be(1); // Only 3 courses, so page 2 has 1 left
        }

        [Fact]
        public async Task AdminGetSearchAsync_NoCoursesExist_ReturnsEmptyList()
        {
            // Arrange
            _adminRepoMock.Setup(r => r.GetQueryAsync(It.IsAny<Expression<Func<Course, object>>[]>()))
                .ReturnsAsync(new List<Course>().AsQueryable());

            _userRepoMock.Setup(r => r.GetQueryAsync())
                .ReturnsAsync(new List<DomainUser>().AsQueryable());

            var search = new CourseSearchDto { CurrentPage = 1, PageSize = 10 };

            // Act
            var result = await _service.AdminGetSearchAsync(search);

            // Assert
            result.Data!.Items.Should().BeEmpty();
        }
    }
}
