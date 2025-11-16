using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs;
using WebApp.DTOs.Auth;
using WebApp.DTOs.Course;
using WebApp.DTOs.Enums;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.Section;
using WebApp.Exceptions.ApiClient;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [TestCaseOrderer("ELearningUI.UnitTest.TestUtils.SequentialOrderer", "ELearningUI.UnitTest")]
    [Collection("WireMock Collection")]
    public class ELearningApiClientCourseTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientCourseTests(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new ELearningApiClient(_httpClient, config);
        }

        #region GetCoursePaging
        [Fact]
        public async Task GetCoursePaging_WithValidInput_ReturnsCoursePaging()
        {
            // Arrange
            var query = new CourseListQueryDto
            {
                Id = null,
                Title = "ASP.NET Core Fundamentals",
                Description = null,
                ShortDescription = null,
                Slug = "aspnet-core-fundamentals",
                ImageUrl = "https://example.com/images/aspnet-core.jpg",
                CategoryId = Guid.Parse("f9a3be88-947b-4d71-8e3d-2a3f7d693fd9"),
                TagId = Guid.Parse("a18bbcff-d8a1-4edb-89e7-1f241d2fd5a2"),
                SearchTerm = "asp.net",
                IsDescending = true,
                OrderBy = "Title",
                Level = 0,
                CurrentPage = 1,
                PageSize = 9
            };

            // Action
            var actualResult = await _client.GetCourseList(query);

            // Assert
            var pagingMetaData = new PagingMetadata
            {
                TotalCount = 18,
                PageSize = 9,
                CurrentPage = 1,
                TotalPages = 2,
                HasNext = true,
                HasPrevious = false,
            };
            var courses = new List<CourseDto>
            {
                new ()
                {
                    Id = Guid.Parse("e5b305d8-d423-44e2-a9da-b83a5a1a5c4c"),
                    Title = "Mastering ASP.NET Core",
                    Description = "A comprehensive course on ASP.NET Core.",
                    ShortDescription = "Learn to build web apps using ASP.NET Core.",
                    Slug = "mastering-aspnet-core",
                    ImageUrl = "https://example.com/images/aspnetcore.jpg",
                    InstructorId = Guid.Parse("a1111111-b222-c333-d444-e55555555555"),
                    InstructorName = "Nguyen Van A",
                    CategoryId = Guid.Parse("78666869-50e3-475c-afc7-f9e11d41294f"),
                    CategoryName = "Web Development",
                    TotalLesson = 20,
                    DurationInHours = 12,
                    Level = 0,
                    Tags =
                    [
                        new CourseTagDto { Id = Guid.Parse("c220bf62-4782-42ad-91d7-829b4f6cb77e"), Name = "ASP.NET", Slug = "asp-net" },
                        new CourseTagDto { Id = Guid.Parse("dc00de51-7ab0-4a30-ba49-7af14e2325bc"), Name = "Backend", Slug = "backend" }
                    ],
                    CreatedDate = DateTime.Parse("2025-06-02T00:00:00.000Z", null, DateTimeStyles.AdjustToUniversal),
                    CreatedBy = Guid.Parse("f1111111-a222-4bbb-cccc-555555555555"),
                    LastModified = null,
                    LastModifiedBy = null,
                    IsEnrolled = true,
                    //LearningProgress = 50
                },
                new ()
                {
                    Id = Guid.Parse("d40272ef-74bf-4893-8a4b-785a49040add"),
                    Title = "Introduction to React",
                    Description = "Learn the basics of React and build interactive UIs.",
                    ShortDescription = "Beginner-friendly React course.",
                    Slug = "intro-to-react",
                    ImageUrl = "https://example.com/images/react.jpg",
                    InstructorId = Guid.Parse("dcb9f71c-983d-4def-8cd5-4b1704853980"),
                    InstructorName = "Tran Thi B",
                    CategoryId = Guid.Parse("f2345678-1234-4bbb-cccc-666666666666"),
                    CategoryName = "Frontend",
                    TotalLesson = 18,
                    DurationInHours = 10,
                    Level = 0,
                    Tags =
                    [
                        new CourseTagDto { Id = Guid.Parse("a3456789-aaaa-bbbb-cccc-dddddddddddd"), Name = "React", Slug = "react" },
                        new CourseTagDto { Id = Guid.Parse("b4567890-aaaa-bbbb-cccc-eeeeeeeeeeee"), Name = "Frontend", Slug = "frontend" }
                    ],
                    CreatedDate = DateTime.Parse("2025-06-02T00:00:00.000Z", null, DateTimeStyles.AdjustToUniversal),
                    CreatedBy = Guid.Parse("d3333333-e444-5555-aaaa-777777777777"),
                    LastModified = null,
                    LastModifiedBy = null,
                    IsEnrolled = false,
                    //LearningProgress = 0
                },
                new() {
                    Id = Guid.Parse("c1234567-89ab-4def-bcde-abcdefabcdef"),
                    Title = "SQL for Data Analysis",
                    Description = "Query and analyze data using SQL.",
                    ShortDescription = "Essential SQL techniques for data analysis.",
                    Slug = "sql-data-analysis",
                    ImageUrl = "https://example.com/images/sql.jpg",
                    InstructorId = Guid.Parse("abc12345-6789-4abc-def0-111122223333"),
                    InstructorName = "Pham Van C",
                    CategoryId = Guid.Parse("bbb22222-cccc-4ddd-eeee-444455556666"),
                    CategoryName = "Data",
                    TotalLesson = 15,
                    DurationInHours = 8,
                    Level = 0,
                    Tags =
                    [
                        new CourseTagDto { Id = Guid.Parse("ddd11111-eeee-4fff-aaaa-777788889999"), Name = "SQL", Slug = "sql" },
                        new CourseTagDto { Id = Guid.Parse("eee22222-ffff-4aaa-bbbb-888899990000"), Name = "Data Analysis", Slug = "data-analysis" }
                    ],
                    CreatedDate = DateTime.Parse("2025-06-02T00:00:00.000Z", null, DateTimeStyles.AdjustToUniversal),
                    CreatedBy = Guid.Parse("f4444444-5555-6666-7777-888888888888"),
                    LastModified = null,
                    LastModifiedBy = null,
                    IsEnrolled = false,
                    //LearningProgress = 0
                },
                new ()
                {
                    Id = Guid.Parse("cdef1234-5678-4abc-def0-123456789abc"),
                    Title = "Docker & Kubernetes Fundamentals",
                    Description = "Containerize your apps and deploy with Kubernetes.",
                    ShortDescription = "Modern DevOps tools made simple.",
                    Slug = "docker-kubernetes",
                    ImageUrl = "https://example.com/images/docker.jpg",
                    InstructorId = Guid.Parse("12345678-aaaa-bbbb-cccc-ddddeeeeffff"),
                    InstructorName = "Le Thi D",
                    CategoryId = Guid.Parse("11112222-3333-4444-aaaa-bbbbbbbbbbbb"),
                    CategoryName = "DevOps",
                    TotalLesson = 25,
                    DurationInHours = 15,
                    Level = 0,
                    Tags =
                    [
                        new CourseTagDto { Id = Guid.Parse("99999999-aaaa-bbbb-cccc-1234567890ab"), Name = "Docker", Slug = "docker" },
                        new CourseTagDto { Id = Guid.Parse("88888888-bbbb-cccc-dddd-abcdefabcdef"), Name = "Kubernetes", Slug = "kubernetes" }
                    ],
                    CreatedDate = DateTime.Parse("2025-06-02T00:00:00.000Z", null, DateTimeStyles.AdjustToUniversal),
                    CreatedBy = Guid.Parse("eeeeeeee-ffff-4aaa-8888-9999aaaaaaaa"),
                    LastModified = null,
                    LastModifiedBy = null,
                    IsEnrolled = true,
                    //LearningProgress = 80
                },
                new ()
                {
                    Id = Guid.Parse("98765432-10ab-4cde-bcde-fedcba987654"),
                    Title = "Python for Automation",
                    Description = "Automate boring tasks using Python.",
                    ShortDescription = "Boost your productivity using Python scripts.",
                    Slug = "python-automation",
                    ImageUrl = "https://example.com/images/python.jpg",
                    InstructorId = Guid.Parse("12344321-5678-4321-8765-abcdefabcdef"),
                    InstructorName = "Vo Van E",
                    CategoryId = Guid.Parse("abcabcab-1234-5678-abcd-efefefefefef"),
                    CategoryName = "Programming",
                    TotalLesson = 16,
                    DurationInHours = 9,
                    Level = 0,
                    Tags =
                    [
                        new CourseTagDto { Id = Guid.Parse("fedcba98-7654-3210-fedc-ba9876543210"), Name = "Python", Slug = "python" },
                        new CourseTagDto { Id = Guid.Parse("12345678-9abc-def0-1234-56789abcdef0"), Name = "Automation", Slug = "automation" }
                    ],
                    CreatedDate = DateTime.Parse("2025-06-02T00:00:00.000Z", null, DateTimeStyles.AdjustToUniversal),
                    CreatedBy = Guid.Parse("56781234-5678-9abc-def0-111111111111"),
                    LastModified = null,
                    LastModifiedBy = null,
                    IsEnrolled = false,
                    //LearningProgress = 0
                }
            };

            var expectedResult = new PagedResult<CourseDto>
            {
                Items = courses,
                Metadata = pagingMetaData
            };

            actualResult.Should().BeEquivalentTo(expectedResult);
        }
        #endregion

        #region GetCourseDetail
        [Fact]
        public async Task GetCourseDetail_Test1_WithValidInput_ReturnsCourseDetail()
        {
            var slugTest = "slugTest";
            var result = await _client.GetCourseDetails(slugTest);

            Assert.NotNull(result);
            Assert.NotNull(result.Level);
            result.Level.Should().Be(CourseLevel.Intermediate);
        }

        [Fact]
        public async Task GetCourseDetails_WithValidInput_ReturnsCourseDetail()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d59e");
            // Act
            var result = await _client.GetCourseDetails(courseId);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(courseId);
            result.Title.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task GetCourseDetails_WithNonExistentId_ThrowsApiNotFoundException()
        {
            // Arrange
            var nonExistentId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d59f");
            // Act
            Func<Task> act = async () => await _client.GetCourseDetails(nonExistentId);
            // Assert
            await act.Should().ThrowAsync<ApiNotFoundException>()
                .WithMessage("*Not found*");
        }
        #endregion

        #region Enroll
        [Fact]
        public async Task EnrollCourse_Test1_WithValidCourseId_EnrollsSuccessfully()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d590");

            // Act
            Func<Task> act = async () => await _client.EnrollCourse(courseId);

            // Assert
            await act.Should().NotThrowAsync();
        }
        [Fact]
        public async Task EnrollCourse_Test2_WithUnauthorizedUser_ThrowsApiUnauthorizedException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d591");

            // Act
            Func<Task> act = async () => await _client.EnrollCourse(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiUnauthorizedException>()
                .WithMessage("*Unauthorized*");
        }
        [Fact]
        public async Task EnrollCourse_Test3_WithNonExistentCourseId_ThrowsApiNotFoundException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d593");

            // Act
            Func<Task> act = async () => await _client.EnrollCourse(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiNotFoundException>()
                .WithMessage("*Not found*");
        }
        [Fact]
        public async Task EnrollCourse_Test4_WithInvalidEnrollmentState_ThrowsApiBadRequestException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d594");

            // Act
            Func<Task> act = async () => await _client.EnrollCourse(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiBadRequestException>()
                .WithMessage("*Badrequest*");
        }
        #endregion

        #region CreateCourseAsync
        private static CreateCourseDto GetCreateDTO() => new CreateCourseDto
        {
            Title = "Create",
            Description = "Advanced C# concepts",
            ShortDescription = "C# deep dive",
            ImageUrl = "https://cdn.com/csharp.jpg",
            CategoryId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d594"),
            DurationInHours = 10,
            Level = CourseLevel.Advanced,
            Sections = new List<CreateCourseSectionDto>(),
            TagIds = new HashSet<Guid> { Guid.Parse("575aa951-b34a-4821-8860-27488c81d594") }
        };

        [Fact]
        public async Task CreateCourseAsync_Test1_WithValidData_ReturnsCreatedCourse()
        {
            // Arrange
            var createDto = GetCreateDTO();

            // Act
            var result = await _client.CreateCourseAsync(createDto);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Create");
            result.CategoryId.Should().Be(createDto.CategoryId);
            result.Level.Should().Be(CourseLevel.Advanced);
        }
        [Fact]
        public async Task CreateCourseAsync_Test2_UnauthorizedRequest_ThrowsApiUnauthorizedException()
        {
            // Arrange
            var createDto = GetCreateDTO();
            createDto.Title = "Unauthorized";

            // Act
            Func<Task> act = async () => await _client.CreateCourseAsync(createDto);

            // Assert
            await act.Should().ThrowAsync<ApiUnauthorizedException>()
                .WithMessage("*Unauthorized*");
        }

        [Fact]
        public async Task CreateCourseAsync_Test3_WithInvalidField_ThrowsApiBadRequestException()
        {
            // Arrange
            var createDto = GetCreateDTO();
            createDto.Title = "BadRequest";

            // Act
            Func<Task> act = async () => await _client.CreateCourseAsync(createDto);

            // Assert
            await act.Should().ThrowAsync<ApiBadRequestException>()
                .WithMessage("*BadRequest*");
        }

        [Fact]
        public async Task CreateCourseAsync_Test4_ForbiddenUser_ThrowsApiForbiddenException()
        {
            // Arrange
            var createDto = GetCreateDTO();
            createDto.Title = "Forbidden";

            // Act
            Func<Task> act = async () => await _client.CreateCourseAsync(createDto);

            await act.Should().ThrowAsync<ApiForbiddenException>()
                .WithMessage("*Forbidden*");
        }

        #endregion

        #region UpdateCourseAsync
        private static UpdateCourseDto GetUpdateDTO() => new UpdateCourseDto
        {
            Id = Guid.Parse("575aa951-b34a-4821-8860-27488c81d590"),
            Title = "Update",
            Description = "Updated description",
            ShortDescription = "Updated short desc",
            ImageUrl = "https://cdn.com/updated-csharp.jpg",
            CategoryId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d590"),
            DurationInHours = 15,
            Level = CourseLevel.Intermediate,
            TagIds = new HashSet<Guid> { Guid.NewGuid() }
        };

        [Fact]
        public async Task UpdateCourseAsync_Test1_WithValidInput_ReturnsUpdatedCourse()
        {
            // Arrange
            var updateDto = GetUpdateDTO();

            // Act
            var result = await _client.UpdateCourseAsync(updateDto.Id, updateDto);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Update");
            result.Description.Should().Be("Updated description");
            result.CategoryId.Should().Be(updateDto.CategoryId);
        }

        [Fact]
        public async Task UpdateCourseAsync_Test2_UnauthorizedRequest_ThrowsApiUnauthorizedException()
        {
            // Arrange
            var updateDto = GetUpdateDTO();
            updateDto.Title = "Unauthorized";

            // Act
            Func<Task> act = async () => await _client.UpdateCourseAsync(updateDto.Id, updateDto);

            // Assert
            await act.Should().ThrowAsync<ApiUnauthorizedException>()
                .WithMessage("*Unauthorized*");
        }

        [Fact]
        public async Task UpdateCourseAsync_Test3_WithInvalidInput_ThrowsApiBadRequestException()
        {
            // Arrange
            var updateDto = GetUpdateDTO();
            updateDto.Title = "BadRequest";

            // Act
            Func<Task> act = async () => await _client.UpdateCourseAsync(updateDto.Id, updateDto);

            // Assert
            await act.Should().ThrowAsync<ApiBadRequestException>()
                .WithMessage("*BadRequest*");
        }

        [Fact]
        public async Task UpdateCourseAsync_Test4_ForbiddenUser_ThrowsApiForbiddenException()
        {
            // Arrange
            var updateDto = GetUpdateDTO();
            updateDto.Title = "Forbidden";

            // Act
            Func<Task> act = async () => await _client.UpdateCourseAsync(updateDto.Id, updateDto);

            // Assert
            await act.Should().ThrowAsync<ApiForbiddenException>()
                .WithMessage("*Forbidden*");
        }

        [Fact]
        public async Task UpdateCourseAsync_Test5_CourseNotFound_ThrowsApiNotFoundException()
        {
            // Arrange
            var updateDto = GetUpdateDTO();
            updateDto.Title = "Not found";

            // Act
            Func<Task> act = async () => await _client.UpdateCourseAsync(updateDto.Id, updateDto);

            // Assert
            await act.Should().ThrowAsync<ApiNotFoundException>()
                .WithMessage("*Not found*");
        }



        #endregion

        #region DeleteCourseAsync
        [Fact]
        public async Task DeleteCourseAsync_Test1_WithValidCourseId_ShouldSucceed()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d590");

            // Act
            Func<Task> act = async () => await _client.DeleteCourseAsync(courseId);

            // Assert
            await act.Should().NotThrowAsync();
        }
        [Fact]
        public async Task DeleteCourseAsync_Test2_Unauthorized_ShouldThrowApiUnauthorizedException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d591");

            // Act
            Func<Task> act = async () => await _client.DeleteCourseAsync(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiUnauthorizedException>()
                .WithMessage("*Unauthorized*");
        }

        [Fact]
        public async Task DeleteCourseAsync_Test3_Forbidden_ShouldThrowApiForbiddenException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d592");

            // Act
            Func<Task> act = async () => await _client.DeleteCourseAsync(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiForbiddenException>()
                .WithMessage("*Forbidden*");
        }

        [Fact]
        public async Task DeleteCourseAsync_Test4_CourseNotFound_ShouldThrowApiNotFoundException()
        {
            // Arrange
            var courseId = Guid.Parse("575aa951-b34a-4821-8860-27488c81d593");

            // Act
            Func<Task> act = async () => await _client.DeleteCourseAsync(courseId);

            // Assert
            await act.Should().ThrowAsync<ApiNotFoundException>()
                .WithMessage("*Not found*");
        }

        #endregion
    }
}
