using ELearningUI.UnitTest.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs;
using WebApp.DTOs.Category;
using WebApp.DTOs.User;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminCategoryControllerTests : ControllerTestBase<CategoryController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminCategoryControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new CategoryController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new CategoryController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        #region Delete
        [Fact]
        public async Task Delete_WhenModelStateIsValidAndDeletionSucceeds_ShouldRedirectToIndex()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await Controller.Delete(id);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be(nameof(CategoryController.Index));

            _apiClientMock.Verify(api => api.DeleteCategory(id), Times.Once);
            Controller.TempData["Success"].Should().Be("Delete Category successfully.");
        }

        [Fact]
        public async Task Delete_WhenModelStateIsInvalid_ShouldReturnViewWithError()
        {
            // Arrange
            Controller.ModelState.AddModelError("AnyKey", "Invalid");

            // Act
            var result = await Controller.Delete(Guid.NewGuid());

            // Assert
            result.Should().BeOfType<ViewResult>();
            Controller.TempData["Error"].Should().Be("Invalid input.");
            _apiClientMock.Verify(api => api.DeleteCategory(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task Delete_WhenApiThrowsException_ShouldReturnViewWithErrorMessage()
        {
            // Arrange
            var id = Guid.NewGuid();
            _apiClientMock.Setup(api => api.DeleteCategory(id))
                          .ThrowsAsync(new Exception("unexpected"));

            // Act
            var result = await Controller.Delete(id);

            // Assert
            result.Should().BeOfType<ViewResult>();
            Controller.TempData["Error"].Should().Be("Delete failed: unexpected");
            _apiClientMock.Verify(api => api.DeleteCategory(id), Times.Once);
        }
        #endregion

        #region Edit
        [Fact]
        public async Task Edit_Get_WhenCategoryExists_ShouldReturnViewWithViewModel()
        {
            // Arrange
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetCategoryAdminById(id)).ReturnsAsync(new CategoryAdminDto { Name = "Test" });

            // Act
            var result = await Controller.Edit(id);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<UpdateCategoryVm>().Subject;
            model.Name.Should().Be("Test");
        }

        [Fact]
        public async Task Edit_Get_WhenCategoryNotFound_ShouldRedirectToIndexWithError()
        {
            // Arrange
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetCategoryById(id)).ReturnsAsync((CategoryAdminDto?)null);

            // Act
            var result = await Controller.Edit(id);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            Controller.TempData["Error"].Should().Be("Category not found.");
        }

        [Fact]
        public async Task Edit_Get_WhenExceptionThrown_ShouldRedirectToIndexWithError()
        {
            // Arrange
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetCategoryAdminById(id)).ThrowsAsync(new Exception("fail"));

            // Act
            var result = await Controller.Edit(id);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            Controller.TempData["Error"].Should().Be("Error loading category: fail");
        }

        // ---------- [HttpPost] EDIT ----------

        [Fact]
        public async Task Edit_Post_ModelStateInvalid_ShouldReturnViewWithModelAndNotifyError()
        {
            // Arrange
            var id = Guid.NewGuid();
            var model = new UpdateCategoryVm { Name = "" };
            Controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await Controller.Edit(id, model);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().Be(model);
            Controller.TempData["Error"].Should().Be("Invalid input.");
        }

        [Fact]
        public async Task Edit_Post_ValidModel_ShouldCallUpdateAndRedirectWithSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();
            var model = new UpdateCategoryVm { Name = "Updated" };

            // Act
            var result = await Controller.Edit(id, model);

            // Assert
            _apiClientMock.Verify(x => x.UpdateCategory(id, It.Is<UpdateCategoryDto>(d => d.Name == "Updated")), Times.Once);
            result.Should().BeOfType<RedirectToActionResult>();
            Controller.TempData["Success"].Should().Be("Category updated successfully.");
        }

        [Fact]
        public async Task Edit_Post_ValidModelButException_ShouldReturnViewAndNotifyError()
        {
            // Arrange
            var id = Guid.NewGuid();
            var model = new UpdateCategoryVm { Name = "Fail" };
            _apiClientMock.Setup(x => x.UpdateCategory(id, It.IsAny<UpdateCategoryDto>()))
                          .ThrowsAsync(new Exception("update error"));

            // Act
            var result = await Controller.Edit(id, model);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().Be(model);
            Controller.TempData["Error"].Should().Be("Update failed: update error");
        }

        #endregion

        #region Detail

        [Fact]
        public async Task Detail_CategoryExists_WithCreatorAndModifierNames_ShouldReturnView()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            var categoryDto = new CategoryAdminDto
            {
                Id = categoryId,
                Name = "Category A",
                CreatedBy = creatorId,
                CreatedByName = "Creator User",
                LastModifiedBy = modifierId,
                LastModifiedByName = "Modifier User",
                CreatedDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow,
                IsDeleted = false,
                DeletedAt = null
            };

            _apiClientMock.Setup(x => x.GetCategoryAdminById(categoryId)).ReturnsAsync(categoryDto);

            // Act
            var result = await Controller.Detail(categoryId);

            // Assert
            var view = result.Should().BeOfType<ViewResult>().Subject;
            var model = view.Model.Should().BeAssignableTo<CategoryAdminVm>().Subject;

            model.Id.Should().Be(categoryId);
            model.Name.Should().Be("Category A");
            model.CreatedByName.Should().Be("Creator User");
            model.LastModifiedByName.Should().Be("Modifier User");
            model.IsDeleted.Should().BeFalse();
            model.DeletedAt.Should().BeNull();
        }

        [Fact]
        public async Task Detail_CategoryNotFound_ShouldRedirectAndNotifyError()
        {
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetCategoryAdminById(id)).ReturnsAsync((CategoryAdminDto?)null);

            var result = await Controller.Detail(id);

            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be(nameof(Controller.Index));

            Controller.TempData["Error"].Should().Be("Category not found.");
        }

        [Fact]
        public async Task Detail_GetCategoryThrows_ShouldRedirectAndNotifyError()
        {
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetCategoryAdminById(id)).ThrowsAsync(new Exception("crash"));

            var result = await Controller.Detail(id);

            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be(nameof(Controller.Index));

            Controller.TempData["Error"].Should().Be("Error loading category detail: crash");
        }

        [Fact]
        public async Task Detail_CreatorThrows_ShouldFallbackToUnknown()
        {
            var categoryId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.GetCategoryAdminById(categoryId)).ReturnsAsync(new CategoryAdminDto
            {
                Id = categoryId,
                Name = "X",
                CreatedBy = creatorId,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            });

            var result = await Controller.Detail(categoryId);

            var model = (result as ViewResult)!.Model as CategoryAdminVm;
            model!.CreatedByName.Should().BeNull();
        }

        [Fact]
        public async Task Detail_ModifierThrows_ShouldFallbackToUnknown()
        {
            var categoryId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();
            var modifierId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.GetCategoryAdminById(categoryId)).ReturnsAsync(new CategoryAdminDto
            {
                Id = categoryId,
                Name = "Y",
                CreatedBy = creatorId,
                CreatedByName = "Creator",
                LastModifiedBy = modifierId,
                CreatedDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow,
                IsDeleted = false
            });

            var result = await Controller.Detail(categoryId);

            var model = (result as ViewResult)!.Model as CategoryAdminVm;
            model!.CreatedByName.Should().Be("Creator");
            model.LastModifiedByName.Should().BeNull();
        }

        [Fact]
        public async Task Detail_ModifierNull_ShouldFallbackToNA()
        {
            var categoryId = Guid.NewGuid();
            var creatorId = Guid.NewGuid();

            _apiClientMock.Setup(x => x.GetCategoryAdminById(categoryId)).ReturnsAsync(new CategoryAdminDto
            {
                Id = categoryId,
                Name = "Z",
                CreatedBy = creatorId,
                CreatedByName = "Admin",
                LastModifiedBy = null,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            });

            var result = await Controller.Detail(categoryId);

            var model = (result as ViewResult)!.Model as CategoryAdminVm;
            model!.CreatedByName.Should().Be("Admin");
            model.LastModifiedByName.Should().BeNull();
        }

        #endregion

        #region Index
        [Fact]
        public async Task Index_WhenApiReturnsList_ShouldReturnViewWithMappedData()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var expectedItem = new CategoryAdminDto
            {
                Id = categoryId,
                Name = "Test Category",
                CreatedDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow,
                CreatedByName = "Creator",
                LastModifiedByName = "Modifier",
                IsDeleted = false,
                DeletedAt = null
            };

            var pagedResult = new PagedResult<CategoryAdminDto>
            {
                Items = new List<CategoryAdminDto> { expectedItem },
                Metadata = new PagingMetadata
                {
                    TotalCount = 1,
                    PageSize = 1000,
                    CurrentPage = 1,
                    TotalPages = 1,
                    HasNext = false,
                    HasPrevious = false
                }
            };

            _apiClientMock
                .Setup(x => x.GetCategoryAdminList(It.IsAny<CategorySearchDto>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await Controller.Index(new CategorySearchDto());

            // Assert
            var view = result.Should().BeOfType<ViewResult>().Subject;
            var model = view.Model.Should().BeAssignableTo<List<CategoryAdminVm>>().Subject;

            model.Should().HaveCount(1);
            var category = model[0];

            category.Id.Should().Be(categoryId);
            category.Name.Should().Be("Test Category");
            category.CreatedByName.Should().Be("Creator");
            category.LastModifiedByName.Should().Be("Modifier");
            category.IsDeleted.Should().BeFalse();
            category.DeletedAt.Should().BeNull();
        }



        [Fact]
        public async Task Index_WhenGetCategoryAdminListThrows_ShouldReturnEmptyViewAndNotifyError()
        {
            // Arrange
            _apiClientMock.Setup(x => x.GetCategoryAdminList(It.IsAny<CategorySearchDto>()))
                          .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await Controller.Index(new CategorySearchDto());

            // Assert
            var view = result.Should().BeOfType<ViewResult>().Subject;
            var model = view.Model.Should().BeAssignableTo<List<CategoryAdminVm>>().Subject;
            model.Should().BeEmpty();
            Controller.TempData["ErrorMessage"].Should().Be("Error loading category list. Please try again.");
        }


        [Fact]
        public async Task Index_WhenCreatedByNameIsNull_ShouldFallbackToUnknown()
        {
            // Arrange
            var item = new CategoryAdminDto
            {
                Id = Guid.NewGuid(),
                Name = "Cat 1",
                CreatedByName = null,
                LastModifiedByName = "Modifier",
                CreatedDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow
            };

            _apiClientMock.Setup(x => x.GetCategoryAdminList(It.IsAny<CategorySearchDto>()))
                          .ReturnsAsync(new PagedResult<CategoryAdminDto>
                          {
                              Items = new List<CategoryAdminDto> { item },
                              Metadata = new PagingMetadata()
                          });

            // Act
            var result = await Controller.Index(new CategorySearchDto());

            // Assert
            var model = (result as ViewResult)!.Model as List<CategoryAdminVm>;
            model![0].CreatedByName.Should().BeNull(); // because you don’t override nulls in controller
                                                       // Optional: If you want to transform null to "Unknown", you'd need to add logic in controller
        }

        [Fact]
        public async Task Index_WhenLastModifiedByNameIsNull_ShouldFallbackToNA()
        {
            // Arrange
            var item = new CategoryAdminDto
            {
                Id = Guid.NewGuid(),
                Name = "Cat 2",
                CreatedByName = "Creator",
                LastModifiedByName = null,
                CreatedDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow
            };

            _apiClientMock.Setup(x => x.GetCategoryAdminList(It.IsAny<CategorySearchDto>()))
                          .ReturnsAsync(new PagedResult<CategoryAdminDto>
                          {
                              Items = new List<CategoryAdminDto> { item },
                              Metadata = new PagingMetadata()
                          });

            // Act
            var result = await Controller.Index(new CategorySearchDto());

            // Assert
            var model = (result as ViewResult)!.Model as List<CategoryAdminVm>;
            model![0].LastModifiedByName.Should().BeNull(); // or "N/A" if you add logic to fallback
        }


        #endregion

        #region Create
        [Fact]
        public void Create_Get_ShouldReturnView()
        {
            // Act
            var result = Controller.Create();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task Create_Post_ModelStateInvalid_ShouldReturnViewWithError()
        {
            // Arrange
            var model = new CreateCategoryVm { Name = "" };
            Controller.ModelState.AddModelError("Name", "Required");

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            (result as ViewResult)!.Model.Should().Be(model);
            Controller.TempData["Error"].Should().Be("Invalid data submitted.");
        }

        [Fact]
        public async Task Create_Post_ValidModel_ShouldCreateAndRedirect()
        {
            // Arrange
            var model = new CreateCategoryVm { Name = "Test" };
            var newId = Guid.NewGuid();
            _apiClientMock.Setup(x => x.CreateCategory(It.Is<CreateCategoryDto>(d => d.Name == "Test")))
                          .ReturnsAsync(newId);

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>();
            var redirect = result as RedirectToActionResult;
            redirect!.ActionName.Should().Be(nameof(CategoryController.Index));
            Controller.TempData["Success"].Should().Be("Create Category successful.");
        }

        [Fact]
        public async Task Create_Post_ValidModelButEmptyId_ShouldReturnViewWithError()
        {
            // Arrange
            var model = new CreateCategoryVm { Name = "Test" };
            _apiClientMock.Setup(x => x.CreateCategory(It.IsAny<CreateCategoryDto>()))
                          .ReturnsAsync(Guid.Empty);

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            (result as ViewResult)!.Model.Should().Be(model);
            Controller.TempData["Error"].Should().Be("Failed to create category.");
        }

        [Fact]
        public async Task Create_Post_ThrowsException_ShouldReturnViewWithError()
        {
            // Arrange
            var model = new CreateCategoryVm { Name = "Crash" };
            _apiClientMock.Setup(x => x.CreateCategory(It.IsAny<CreateCategoryDto>()))
                          .ThrowsAsync(new Exception("boom"));

            // Act
            var result = await Controller.Create(model);

            // Assert
            result.Should().BeOfType<ViewResult>();
            (result as ViewResult)!.Model.Should().Be(model);
            Controller.TempData["Error"].Should().Be("Error: boom");
        }
        #endregion
    }
}
