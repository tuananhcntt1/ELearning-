using ELearningUI.UnitTest.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Tag;
using WebApp.DTOs.User;
using WebApp.Interfaces;
using WebApp.ViewModels.Tag;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminTagControllerTests : ControllerTestBase<TagController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminTagControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new TagController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new TagController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        #region Index
        [Fact]
        public async Task Index_ShouldReturnView_WithMappedTagsAndUsers()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            var tagDtos = new List<TagDto>
    {
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Tag 1",
            Slug = "tag-1",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = creatorId,
            LastModified = DateTime.UtcNow,
            LastModifiedBy = modifierId
        }
    };

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(tagDtos);

            _apiClientMock.Setup(x => x.GetUserById(creatorId))
                .ReturnsAsync(new UserDto(FullName: "Alice Creator"));

            _apiClientMock.Setup(x => x.GetUserById(modifierId))
                .ReturnsAsync(new UserDto(FullName: "Bob Modifier"));

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<TagVm>>(viewResult.Model);
            var tagVm = model[0];

            Assert.Equal("Alice Creator", tagVm.CreateName);
            Assert.Equal("Bob Modifier", tagVm.ModifyName);
        }

        [Fact]
        public async Task Index_ShouldHandleEmptyCreatedBy_AndNullModifiedBy()
        {
            // Arrange
            var tagDtos = new List<TagDto>
    {
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Tag 2",
            Slug = "tag-2",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = Guid.Empty,
            LastModified = null,
            LastModifiedBy = null
        }
    };

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(tagDtos);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<TagVm>>(viewResult.Model);
            var tagVm = model[0];

            Assert.Equal("Unknown", tagVm.CreateName);
            Assert.Equal("N/A", tagVm.ModifyName);
        }

        [Fact]
        public async Task Index_ShouldHandleCreatorLookupException()
        {
            // Arrange
            var creatorId = Guid.NewGuid();

            var tagDtos = new List<TagDto>
    {
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Tag 3",
            Slug = "tag-3",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = creatorId,
            LastModified = null,
            LastModifiedBy = null
        }
    };

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(tagDtos);

            _apiClientMock.Setup(x => x.GetUserById(creatorId))
                .ThrowsAsync(new Exception("User not found"));

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<TagVm>>(viewResult.Model);
            var tagVm = model[0];

            Assert.Equal("Unknown", tagVm.CreateName);
            Assert.Equal("N/A", tagVm.ModifyName);
        }

        [Fact]
        public async Task Index_ShouldHandleModifierLookupException()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            var tagDtos = new List<TagDto>
    {
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Tag 4",
            Slug = "tag-4",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = creatorId,
            LastModified = DateTime.UtcNow,
            LastModifiedBy = modifierId
        }
    };

            _apiClientMock.Setup(x => x.GetTagList())
                .ReturnsAsync(tagDtos);

            _apiClientMock.Setup(x => x.GetUserById(creatorId))
                .ReturnsAsync(new UserDto(FullName: "Valid Creator"));

            _apiClientMock.Setup(x => x.GetUserById(modifierId))
                .ThrowsAsync(new Exception("Modifier not found"));

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<TagVm>>(viewResult.Model);
            var tagVm = model[0];

            Assert.Equal("Valid Creator", tagVm.CreateName);
            Assert.Equal("Unknown", tagVm.ModifyName);
        }

        [Fact]
        public async Task Index_ShouldHandleApiException_AndSetTempDataError()
        {
            // Arrange
            _apiClientMock.Setup(x => x.GetTagList())
                .ThrowsAsync(new Exception("API failed"));

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsAssignableFrom<List<TagVm>>(viewResult.Model);
            Assert.True(Controller.TempData.ContainsKey("ErrorMessage"));
        }

        #endregion

        #region Detail
        [Fact]
        public async Task Details_ShouldRedirect_WhenTagNotFound()
        {
            // Arrange
            _apiClientMock.Setup(x => x.GetTagByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((TagDto?)null);

            // Act
            var result = await Controller.Details(Guid.NewGuid());

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirectResult.ActionName);
        }

        [Fact]
        public async Task Details_ShouldReturnView_WhenCreatorAndModifierAreNullOrEmpty()
        {
            // Arrange
            var tag = new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "Tag 1",
                Slug = "tag-1",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.Empty,
                LastModifiedBy = null
            };

            _apiClientMock.Setup(x => x.GetTagByIdAsync(tag.Id))
                .ReturnsAsync(tag);

            // Act
            var result = await Controller.Details(tag.Id);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<TagVm>(viewResult.Model);

            Assert.Equal("Unknown", model.CreateName);
            Assert.Equal("N/A", model.ModifyName);
        }

        [Fact]
        public async Task Details_ShouldReturnView_WithCreatorAndModifierInfo()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            var tag = new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "Tag 2",
                Slug = "tag-2",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = creatorId,
                LastModifiedBy = modifierId,
                LastModified = DateTime.UtcNow
            };

            _apiClientMock.Setup(x => x.GetTagByIdAsync(tag.Id))
                .ReturnsAsync(tag);

            _apiClientMock.Setup(x => x.GetUserById(creatorId))
                .ReturnsAsync(new UserDto(FullName: "Alice Creator"));

            _apiClientMock.Setup(x => x.GetUserById(modifierId))
                .ReturnsAsync(new UserDto(FullName: "Bob Modifier"));

            // Act
            var result = await Controller.Details(tag.Id);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<TagVm>(viewResult.Model);

            Assert.Equal("Alice Creator", model.CreateName);
            Assert.Equal("Bob Modifier", model.ModifyName);
        }

        [Fact]
        public async Task Details_ShouldReturnView_WhenUserLookupsThrow()
        {
            // Arrange
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            var tag = new TagDto
            {
                Id = Guid.NewGuid(),
                Name = "Tag 3",
                Slug = "tag-3",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = creatorId,
                LastModifiedBy = modifierId
            };

            _apiClientMock.Setup(x => x.GetTagByIdAsync(tag.Id))
                .ReturnsAsync(tag);

            _apiClientMock.Setup(x => x.GetUserById(creatorId))
                .ThrowsAsync(new Exception("Creator not found"));

            _apiClientMock.Setup(x => x.GetUserById(modifierId))
                .ThrowsAsync(new Exception("Modifier not found"));

            // Act
            var result = await Controller.Details(tag.Id);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<TagVm>(viewResult.Model);

            Assert.Equal("Unknown", model.CreateName);
            Assert.Equal("Unknown", model.ModifyName);
        }

        [Fact]
        public async Task Details_ShouldRedirect_WhenApiThrows()
        {
            // Arrange
            _apiClientMock.Setup(x => x.GetTagByIdAsync(It.IsAny<Guid>()))
                .ThrowsAsync(new Exception("Some failure"));

            // Act
            var result = await Controller.Details(Guid.NewGuid());

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirectResult.ActionName);
        }

        #endregion

        #region create
        [Fact]
        public void Create_Get_ShouldReturnView()
        {
            // Act
            var result = Controller.Create();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Null(viewResult.Model); // or: no model explicitly passed
        }

        [Fact]
        public async Task Create_Post_ShouldReturnView_WhenModelStateIsInvalid()
        {
            // Arrange
            Controller.ModelState.AddModelError("Name", "Required");
            var model = new CreateTagVm { Name = "" };

            // Act
            var result = await Controller.Create(model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<CreateTagVm>(viewResult.Model);
            Assert.Same(model, returnedModel);
        }

        [Fact]
        public async Task Create_Post_ShouldRedirectToIndex_WhenCreateSucceeds()
        {
            // Arrange
            var model = new CreateTagVm { Name = "New Tag" };
            var newTagId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.CreateTagAsync(model))
                .ReturnsAsync(newTagId);

            // Act
            var result = await Controller.Create(model);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Create_Post_ShouldReturnView_WhenApiReturnsEmptyGuid()
        {
            // Arrange
            var model = new CreateTagVm { Name = "New Tag" };

            _apiClientMock.Setup(x => x.CreateTagAsync(model))
                .ReturnsAsync(Guid.Empty);

            // Act
            var result = await Controller.Create(model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<CreateTagVm>(viewResult.Model);
            Assert.Same(model, returnedModel);
        }

        [Fact]
        public async Task Create_Post_ShouldReturnView_WhenApiThrowsException()
        {
            // Arrange
            var model = new CreateTagVm { Name = "New Tag" };

            _apiClientMock.Setup(x => x.CreateTagAsync(model))
                .ThrowsAsync(new Exception("Unexpected"));

            // Act
            var result = await Controller.Create(model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var returnedModel = Assert.IsType<CreateTagVm>(viewResult.Model);
            Assert.Same(model, returnedModel);
        }

        #endregion

        #region Edit
        [Fact]
        public async Task Edit_Get_ShouldReturnView_WhenTagExists()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            var tagDto = new TagDto
            {
                Id = tagId,
                Name = "Tag 1",
                Slug = "tag-1",
                CreatedDate = DateTime.UtcNow,
                CreatedBy = Guid.NewGuid()
            };

            _apiClientMock.Setup(x => x.GetTagByIdAsync(tagId))
                .ReturnsAsync(tagDto);

            var expectedVm = new UpdateTagVm { Id = tagDto.Id.ToString(), Name = tagDto.Name };


            // Act
            var result = await Controller.Edit(tagId);
            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<UpdateTagVm>(viewResult.Model);
            Assert.Equal(tagId.ToString(), model.Id);
        }

        [Fact]
        public async Task Edit_Get_ShouldRedirect_WhenTagIsNull()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetTagByIdAsync(tagId))
                .ReturnsAsync((TagDto?)null);

            // Act
            var result = await Controller.Edit(tagId);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Get_ShouldRedirect_WhenApiThrows()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetTagByIdAsync(tagId))
                .ThrowsAsync(new Exception("Unexpected"));

            // Act
            var result = await Controller.Edit(tagId);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Post_ShouldReturnView_WhenModelStateInvalid()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            var model = new UpdateTagVm { Id = tagId.ToString(), Name = "" };
            Controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await Controller.Edit(tagId, model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Same(model, viewResult.Model);
        }

        [Fact]
        public async Task Edit_Post_ShouldRedirect_WhenUpdateSucceeds()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            var model = new UpdateTagVm { Id = tagId.ToString(), Name = "Updated" };

            _apiClientMock.Setup(x => x.UpdateTagAsync(tagId, model))
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Edit(tagId, model);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Edit_Post_ShouldReturnView_WhenUpdateFails()
        {
            // Arrange
            var tagId = Guid.NewGuid();
            var model = new UpdateTagVm { Id = tagId.ToString(), Name = "Updated" };

            _apiClientMock.Setup(x => x.UpdateTagAsync(tagId, model))
                .ThrowsAsync(new Exception("Update failed"));

            // Act
            var result = await Controller.Edit(tagId, model);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Same(model, viewResult.Model);
        }

        #endregion

        #region Delete
        [Fact]
        public async Task Delete_ShouldRedirectAndShowError_WhenIdIsEmpty()
        {
            // Arrange
            var id = Guid.Empty;

            // Act
            var result = await Controller.Delete(id);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Delete_ShouldRedirectAndShowSuccess_WhenDeletionSucceeds()
        {
            // Arrange
            var id = Guid.NewGuid();

            _apiClientMock.Setup(x => x.DeleteTagAsync(id))
                .ReturnsAsync(true);

            // Act
            var result = await Controller.Delete(id);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        [Fact]
        public async Task Delete_ShouldRedirectAndShowError_WhenDeletionFails()
        {
            // Arrange
            var id = Guid.NewGuid();

            _apiClientMock.Setup(x => x.DeleteTagAsync(id))
                .ReturnsAsync(false);

            // Act
            var result = await Controller.Delete(id);

            // Assert
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(Controller.Index), redirect.ActionName);
        }

        #endregion
    }
}
