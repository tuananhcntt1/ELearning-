using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningUI.UnitTest.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;
using WebApp.DTOs.Enums;
using WebApp.DTOs.Category;
using WebApp.DTOs.Tag;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminCourseControllerTests : ControllerTestBase<CourseController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminCourseControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();

                var controller = new CourseController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new CourseController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        #region Index
        [Fact]
        public async Task Index_WithValidCourses_ReturnsViewWithMappedCourseList()
        {
            // Arrange
            var query = new CourseListQueryDto { PageSize = 10 };

            var tagId = Guid.NewGuid();
            var courseId = Guid.NewGuid();
            var instructorId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();

            var apiResult = new PagedResult<CourseDto>
            {
                Items = new List<CourseDto>
        {
            new CourseDto
            {
                Id = courseId,
                Title = "Test Course",
                Description = "A detailed test course.",
                ShortDescription = "Short",
                Slug = "test-course",
                ImageUrl = "img.jpg",
                InstructorId = instructorId,
                InstructorName = "Jane Smith",
                CategoryId = categoryId,
                CategorySlug = "programming",
                CategoryName = "Programming",
                TotalLesson = 12,
                DurationInHours = 8,
                Level = CourseLevel.Intermediate,
                TotalEnrolled = 150,
                IsEnrolled = true,
                Tags = new List<CourseTagDto>
                {
                    new CourseTagDto { Id = tagId, Name = "C#", Slug = "csharp" }
                },
                CreatedDate = new DateTime(2024, 1, 1),
                CreatedBy = Guid.NewGuid(),
                LastModified = new DateTime(2024, 6, 1),
                LastModifiedBy = Guid.NewGuid()
            }
        },
                Metadata = new PagingMetadata
                {
                    TotalCount = 1,
                    PageSize = 10,
                    CurrentPage = 1,
                    TotalPages = 1,
                    HasNext = false,
                    HasPrevious = false
                }
            };

            _apiClientMock
                .Setup(x => x.GetCourseList(It.IsAny<CourseListQueryDto>()))
                .ReturnsAsync(apiResult);

            // Act
            var result = await Controller.Index(query);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewResult = result as ViewResult;
            viewResult.Should().NotBeNull();

            var model = viewResult!.Model as PagedResult<CourseVm>;
            model.Should().NotBeNull();
            model!.Items.Should().HaveCount(1);

            var course = model.Items.First();
            course.Id.Should().Be(courseId);
            course.Title.Should().Be("Test Course");
            course.Description.Should().Be("A detailed test course.");
            course.ShortDescription.Should().Be("Short");
            course.Slug.Should().Be("test-course");
            course.ImageUrl.Should().Be("img.jpg");
            course.InstructorId.Should().Be(instructorId);
            course.InstructorName.Should().Be("Jane Smith");
            course.CategoryId.Should().Be(categoryId);
            course.CategorySlug.Should().Be("programming");
            course.CategoryName.Should().Be("Programming");
            course.TotalLesson.Should().Be(12);
            course.DurationInHours.Should().Be(8);
            course.Level.Should().Be(CourseLevel.Intermediate);
            course.TotalEnrolled.Should().Be(150);
            course.IsEnrolled.Should().BeTrue();
            course.Tags.Should().ContainSingle(t => t.Name == "C#" && t.Slug == "csharp");
            course.CreatedDate.Should().Be(new DateTime(2024, 1, 1));
            course.LastModified.Should().Be(new DateTime(2024, 6, 1));

            model.Metadata.TotalCount.Should().Be(1);
            model.Metadata.TotalPages.Should().Be(1);
            model.Metadata.HasNext.Should().BeFalse();

            _apiClientMock.Verify(x =>
                x.GetCourseList(It.Is<CourseListQueryDto>(q => q.PageSize == int.MaxValue)), Times.Once);
        }

        [Fact]
        public async Task Index_WhenNoCourses_ReturnsViewWithEmptyList()
        {
            // Arrange
            var query = new CourseListQueryDto();

            var apiResult = new PagedResult<CourseDto>
            {
                Items = new List<CourseDto>(),
                Metadata = new PagingMetadata
                {
                    TotalCount = 0,
                    PageSize = 1000,
                    CurrentPage = 1,
                    TotalPages = 0,
                    HasNext = false,
                    HasPrevious = false
                }
            };

            _apiClientMock
                .Setup(x => x.GetCourseList(It.IsAny<CourseListQueryDto>()))
                .ReturnsAsync(apiResult);

            // Act
            var result = await Controller.Index(query);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var model = ((ViewResult)result).Model as PagedResult<CourseVm>;
            model!.Items.Should().BeEmpty();
            model.Metadata.TotalCount.Should().Be(0);
        }

        #endregion

        #region Create
        [Fact]
        public async Task GetCreate_ReturnsViewWithViewBags()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var tagId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.GetCategoryList())
                .ReturnsAsync(new List<CategoryDto> { new() { Id = categoryId, Name = "Dev" } });

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(new List<TagDto> { new() { Id = tagId, Name = "C#" } });

            // Act
            var result = await Controller.Create();

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewResult = result as ViewResult;
            viewResult!.Model.Should().BeOfType<CreateCourseVm>();

            var level = Controller.ViewBag.Level as SelectList;
            var categories = Controller.ViewBag.Categories as SelectList;
            var tags = Controller.ViewBag.TagIds as SelectList;

            level.Should().NotBeNull();
            categories.Should().NotBeNull();
            tags.Should().NotBeNull();

            categories!.Count().Should().Be(1);
            tags!.Count().Should().Be(1);
        }

        [Fact]
        public async Task PostCreate_WithInvalidModelState_ReturnsViewWithErrors()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var tagId = Guid.NewGuid();

            var model = new CreateCourseVm
            {
                Title = "",
                CategoryId = Guid.Empty,
                DurationInHours = 0,
                TagIds = new HashSet<Guid> { tagId }
            };

            Controller.ModelState.AddModelError(nameof(CreateCourseVm.CategoryId), "Category is required.");
            Controller.ModelState.AddModelError(nameof(CreateCourseVm.DurationInHours), "Duration must be greater than 0.");

            _apiClientMock.Setup(x => x.GetCategoryList())
                .ReturnsAsync(new List<CategoryDto> { new() { Id = categoryId, Name = "Backend" } });

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(new List<TagDto> { new() { Id = tagId, Name = "C#" } });

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewResult = result as ViewResult;
            viewResult!.Model.Should().Be(model);

            var level = Controller.ViewBag.Level as SelectList;
            var categories = Controller.ViewBag.Categories as SelectList;
            var tags = Controller.ViewBag.TagIds as SelectList;

            level.Should().NotBeNull();
            categories.Should().NotBeNull();
            tags.Should().NotBeNull();

            Controller.TempData["Error"].Should().NotBeNull();
            Controller.TempData["Error"]!.ToString()!.Should().Contain("ModelState Invalid!");
        }

        [Fact]
        public async Task PostCreate_WithFullValidModel_CreatesCourseAndRedirects()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var tagId = Guid.NewGuid();

            var model = new CreateCourseVm
            {
                Title = "Advanced ASP.NET Core",
                Description = "Full backend course",
                ShortDescription = "Backend Dev",
                ImageUrl = "img-url.jpg",
                CategoryId = categoryId,
                DurationInHours = 20,
                Level = CourseLevel.Advanced,
                TagIds = new HashSet<Guid> { tagId },
                Sections = new List<CreateCourseSectionVm>
        {
            new CreateCourseSectionVm
            {
                Name = "Introduction",
                Lessons = new List<CreateCourseSectionLessonVm>
                {
                    new CreateCourseSectionLessonVm
                    {
                        Title = "Lesson 1",
                        Description = "Intro desc",
                        VideoUrl = "https://video.com/v1",
                        Content = "HTML content",
                        DurationInMinutes = 15
                    }
                }
            }
        }
            };

            _apiClientMock.Setup(x => x.GetCategoryList())
                .ReturnsAsync(new List<CategoryDto> { new() { Id = categoryId, Name = "Backend" } });

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(new List<TagDto> { new() { Id = tagId, Name = "ASP.NET" } });

            _apiClientMock.Setup(x => x.CreateCourseAsync(It.IsAny<CreateCourseDto>()))
                .ReturnsAsync(new CourseDto { Id = Guid.NewGuid(), Title = model.Title });

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be("Index");

            Controller.TempData["Success"].ToString().Should().Contain("Create Course Successfully!");

            // Verify mapping input
            _apiClientMock.Verify(x => x.CreateCourseAsync(It.Is<CreateCourseDto>(dto =>
                dto.Title == model.Title &&
                dto.Description == model.Description &&
                dto.CategoryId == model.CategoryId &&
                dto.Level == model.Level &&
                dto.Sections.Count == 1 &&
                dto.Sections.First().Lessons.Count == 1 &&
                dto.Sections.First().Lessons.First().Title == "Lesson 1"
            )), Times.Once);
        }

        [Fact]
        public async Task PostCreate_WithValidationErrors_ReturnsViewWithModelStateErrors()
        {
            // Arrange
            var model = new CreateCourseVm
            {
                Title = "Invalid Course",
                CategoryId = Guid.Empty, // Invalid
                DurationInHours = 0, // Invalid
                TagIds = new HashSet<Guid> { Guid.NewGuid() },
                Sections = new List<CreateCourseSectionVm>() // Still provide some data
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(new List<CategoryDto>());
            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(new List<TagDto>());

            Controller.ModelState.AddModelError(nameof(CreateCourseVm.CategoryId), "Category is required.");
            Controller.ModelState.AddModelError(nameof(CreateCourseVm.DurationInHours), "Duration must be greater than 0.");

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewModel = (result as ViewResult)!.Model as CreateCourseVm;
            viewModel.Should().Be(model);

            Controller.TempData["Error"].ToString().Should().Contain("ModelState Invalid!");
        }


        #endregion

        #region Edit
        [Fact]
        public async Task PostEdit_WithInvalidModelState_ReturnsViewWithError()
        {
            // Arrange
            var slug = "intro-to-csharp";
            var model = new UpdateCourseVm
            {
                Id = Guid.NewGuid(),
                Title = "Broken Course",
                CategoryId = Guid.Empty,
                DurationInHours = 0,
                Level = CourseLevel.Beginner,
                TagIds = new HashSet<Guid>()
            };

            Controller.ModelState.AddModelError(nameof(UpdateCourseVm.CategoryId), "Required");
            Controller.ModelState.AddModelError(nameof(UpdateCourseVm.DurationInHours), "Invalid");

            // Act
            var result = await Controller.Edit(slug, model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewResult = result as ViewResult;
            viewResult!.Model.Should().Be(model);

            Controller.TempData["Error"].Should().NotBeNull();
            Controller.TempData["Error"]!.ToString()!.Should().Contain("ModelState Invalid!");
        }

        [Fact]
        public async Task PostEdit_WithValidModel_UpdatesCourseAndRedirects()
        {
            // Arrange
            var slug = "intro-to-csharp";
            var courseId = Guid.NewGuid();
            var tagId = Guid.NewGuid();

            var model = new UpdateCourseVm
            {
                Id = courseId,
                Title = "Updated Course",
                CategoryId = Guid.NewGuid(),
                DurationInHours = 10,
                Level = CourseLevel.Advanced,
                TagIds = new HashSet<Guid> { tagId }
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(new List<CategoryDto>());
            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(new List<TagDto>());

            _apiClientMock.Setup(x => x.UpdateCourseAsync(courseId, It.IsAny<UpdateCourseDto>()))
                .ReturnsAsync(new CourseDto { Id = courseId, Title = model.Title });

            // Act
            var result = await Controller.Edit(slug, model);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be("Index");

            Controller.TempData["Success"].Should().NotBeNull();
            Controller.TempData["Success"]!.ToString()!.Should().Contain("Update Course Successfully!");

            _apiClientMock.Verify(x => x.UpdateCourseAsync(model.Id, It.Is<UpdateCourseDto>(
                dto => dto.Title == model.Title &&
                       dto.Level == model.Level &&
                       dto.TagIds.SetEquals(model.TagIds!)
            )), Times.Once);
        }

        [Fact]
        public async Task PostEdit_WhenExceptionThrown_ReturnsViewWithError()
        {
            // Arrange
            var slug = "intro-to-csharp";
            var model = new UpdateCourseVm
            {
                Id = Guid.NewGuid(),
                Title = "Course",
                CategoryId = Guid.NewGuid(),
                DurationInHours = 5,
                Level = CourseLevel.Beginner,
                TagIds = new HashSet<Guid>()
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(new List<CategoryDto>());
            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(new List<TagDto>());

            _apiClientMock.Setup(x => x.UpdateCourseAsync(model.Id, It.IsAny<UpdateCourseDto>()))
                .ThrowsAsync(new Exception("Something failed"));

            // Act
            var result = await Controller.Edit(slug, model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            var viewResult = result as ViewResult;
            viewResult!.Model.Should().Be(model);

            Controller.TempData["Error"].Should().NotBeNull();
            Controller.TempData["Error"]!.ToString()!.Should().Contain("Something failed");
        }

        [Fact]
        public async Task PostEdit_WithValidModel_SetsViewBags()
        {
            // Arrange
            var model = new UpdateCourseVm
            {
                Id = Guid.NewGuid(),
                Title = "Test",
                CategoryId = Guid.NewGuid(),
                DurationInHours = 5,
                Level = CourseLevel.Beginner,
                TagIds = new HashSet<Guid> { Guid.NewGuid() }
            };

            _apiClientMock.Setup(x => x.GetCategoryList()).ReturnsAsync(new List<CategoryDto>());
            _apiClientMock.Setup(x => x.GetTagList()).ReturnsAsync(new List<TagDto>());
            _apiClientMock.Setup(x => x.UpdateCourseAsync(model.Id, It.IsAny<UpdateCourseDto>()))
                .ReturnsAsync(new CourseDto());

            // Act
            await Controller.Edit("slug", model);

            // Assert
            ((object)Controller.ViewBag.Level).Should().NotBeNull();
            ((object)Controller.ViewBag.Categories).Should().NotBeNull();
            ((object)Controller.ViewBag.TagIds).Should().NotBeNull();
        }
        #endregion

        #region Delete
        [Fact]
        public async Task Delete_WithValidCourseId_DeletesCourseAndRedirects()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.DeleteCourseAsync(courseId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Delete(courseId);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be("Index");
            redirect.ControllerName.Should().Be("Course");

            Controller.TempData["Success"].Should().NotBeNull();
            Controller.TempData["Success"]!.ToString().Should().Contain("Delete Course Successfully!");

            _apiClientMock.Verify(x => x.DeleteCourseAsync(courseId), Times.Once);
        }
        [Fact]
        public async Task Delete_WhenExceptionThrown_SetsErrorAndRedirects()
        {
            // Arrange
            var courseId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.DeleteCourseAsync(courseId))
                .ThrowsAsync(new Exception("Failed to delete"));

            // Act
            var result = await Controller.Delete(courseId);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be("Index");
            redirect.ControllerName.Should().Be("Course");

            Controller.TempData["Error"].Should().NotBeNull();
            Controller.TempData["Error"]!.ToString().Should().Contain("Failed to delete");

            _apiClientMock.Verify(x => x.DeleteCourseAsync(courseId), Times.Once);
        }

        #endregion
    }
}
