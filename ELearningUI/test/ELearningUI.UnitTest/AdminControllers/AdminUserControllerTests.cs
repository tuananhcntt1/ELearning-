using ELearningUI.UnitTest.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WebApp.Areas.Admin.Controllers;
using WebApp.DTOs.Enums;
using WebApp.DTOs.User;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.User;

namespace ELearningUI.UnitTest.AdminControllers
{
    public class AdminUserControllerTests : ControllerTestBase<UserController>
    {
        private readonly Mock<IELearningApiClient> _apiClientMock;

        public AdminUserControllerTests()
            : base(mapper =>
            {
                var apiClientMock = new Mock<IELearningApiClient>();
                var controller = new UserController(apiClientMock.Object, mapper);
                return controller;
            })
        {
            _apiClientMock = new Mock<IELearningApiClient>();
            Controller = new UserController(_apiClientMock.Object, Mapper)
            {
                TempData = Controller.TempData // Preserve base class TempData
            };
        }

        #region Index
        [Fact]
        public async Task Index_ShouldReturnViewWithMappedUserList()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var createdBy = Guid.NewGuid();
            var modifiedBy = Guid.NewGuid();

            var userDtos = new List<UserDto>
                {
                    new UserDto(
                        Id: userId,
                        UserName: "johndoe",
                        Email: "john@example.com",
                        FullName: "John Doe",
                        DateOfBirth: new DateTime(1990, 5, 10),
                        Address: "123 Main St",
                        CreatedDate: new DateTime(2024, 1, 1),
                        CreatedBy: createdBy,
                        LastModified: new DateTime(2024, 6, 1),
                        LastModifiedBy: modifiedBy,
                        Roles: new List<string> { "Admin", "User" }
                    )
                };

            _apiClientMock.Setup(x => x.GetUserList()).ReturnsAsync(userDtos);

            // Act
            var result = await Controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<List<UserVm>>().Subject;

            model.Should().HaveCount(1);
            var vm = model.First();

            vm.Id.Should().Be(userId);
            vm.Username.Should().Be("johndoe");
            vm.Email.Should().Be("john@example.com");
            vm.FullName.Should().Be("John Doe");
            vm.DateOfBirth.Should().Be(new DateTime(1990, 5, 10));
            vm.Address.Should().Be("123 Main St");
            vm.CreatedDate.Should().Be(new DateTime(2024, 1, 1));
            vm.CreatedBy.Should().Be(createdBy);
            vm.LastModified.Should().Be(new DateTime(2024, 6, 1));
            vm.LastModifiedBy.Should().Be(modifiedBy);
            vm.Roles.Should().BeEquivalentTo(new List<string> { "Admin", "User" });

            _apiClientMock.Verify(x => x.GetUserList(), Times.Once);
        }

        #endregion

        #region Create
        [Fact]
        public void Create_Get_ShouldReturnViewWithAvailableRoles()
        {
            // Act
            var result = Controller.Create();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<CreateUserVm>().Subject;

            model.AvailableRoles.Should().ContainKeys("User", "Admin");
            model.AvailableRoles["User"].Should().Be("User");
            model.AvailableRoles["Admin"].Should().Be("Admin");
        }

        [Fact]
        public async Task Create_Post_ValidInput_ShouldRedirectToIndex()
        {
            // Arrange
            var dto = new CreateUserDto(
                Username: "johndoe",
                Email: "john@example.com",
                Password: "Password123!",
                FullName: "John Doe",
                DateOfBirth: new DateTime(1990, 1, 1),
                Address: "123 Main St",
                Roles: new List<string> { "User" }
            );

            var returnedDto = new UserDto(Id: Guid.NewGuid(), UserName: dto.Username, Email: dto.Email);

            _apiClientMock.Setup(x => x.CreateUser(dto)).ReturnsAsync(returnedDto);

            // Act
            var result = await Controller.Create(dto);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _apiClientMock.Verify(x => x.CreateUser(dto), Times.Once);
        }

        [Fact]
        public async Task Create_Post_ApiThrows_ShouldReturnViewWithViewModel()
        {
            // Arrange
            var dto = new CreateUserDto(
                Username: "johndoe",
                Email: "invalid-email",
                Password: "short",
                FullName: null,
                DateOfBirth: null,
                Address: null,
                Roles: new List<string> { "Admin" }
            );

            _apiClientMock
                .Setup(x => x.CreateUser(dto))
                .ThrowsAsync(new ApiBadRequestException("Validation failed"));

            // Act
            var result = await Controller.Create(dto);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<CreateUserVm>().Subject;

            model.Username.Should().Be(dto.Username);
            model.Email.Should().Be(dto.Email);
            model.Roles.Should().BeEquivalentTo(dto.Roles.Select(r => Enum.Parse<UserRole>(r)));
            _apiClientMock.Verify(x => x.CreateUser(dto), Times.Once);
        }

        #endregion

        #region Edit
        [Fact]
        public async Task Edit_Get_ShouldReturnViewWithMappedUser()
        {
            // Arrange
            var id = Guid.NewGuid();
            var userDto = new UserDto(
                Id: id,
                UserName: "johndoe",
                Email: "john@example.com",
                FullName: "John Doe",
                DateOfBirth: new DateTime(1990, 1, 1),
                Address: "123 Main St",
                CreatedDate: DateTime.UtcNow.AddDays(-10),
                CreatedBy: Guid.NewGuid(),
                LastModified: DateTime.UtcNow,
                LastModifiedBy: Guid.NewGuid(),
                Roles: new List<string> { "Admin" }
            );

            _apiClientMock.Setup(x => x.GetUserById(id)).ReturnsAsync(userDto);

            // Act
            var result = await Controller.Edit(id);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<UpdateUserForAdminVm>().Subject;

            model.Id.Should().Be(id);
            model.Username.Should().Be(userDto.UserName);
            model.Email.Should().Be(userDto.Email);
            model.FullName.Should().Be(userDto.FullName);
            model.Roles.Should().BeEquivalentTo(new[] { "Admin" });
            model.AvailableRoles.Should().ContainKeys("User", "Admin");

            _apiClientMock.Verify(x => x.GetUserById(id), Times.Once);
        }

        [Fact]
        public async Task Edit_Get_UserNotFound_ShouldReturnNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _apiClientMock.Setup(x => x.GetUserById(id)).ReturnsAsync((UserDto?)null);

            // Act
            var result = await Controller.Edit(id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Edit_Post_ValidModel_ShouldUpdateAndRedirect()
        {
            // Arrange
            var id = Guid.NewGuid();
            var vm = new UpdateUserForAdminVm
            {
                Id = id,
                FullName = "Updated Name",
                Email = "john@example.com",
                Address = "123 Updated St",
                Roles = new List<string> { "Admin" }
            };

            var updatedDto = new UserDto(
                Id: id,
                UserName: "johndoe",
                Email: vm.Email,
                FullName: vm.FullName,
                DateOfBirth: vm.DateOfBirth,
                Address: vm.Address,
                CreatedDate: DateTime.UtcNow.AddDays(-10),
                CreatedBy: Guid.NewGuid(),
                LastModified: DateTime.UtcNow,
                LastModifiedBy: Guid.NewGuid(),
                Roles: vm.Roles
            );

            _apiClientMock
                .Setup(x => x.UpdateUser(id, It.IsAny<UpdateUserForAdminDto>()))
                .ReturnsAsync(updatedDto);

            // Act
            var result = await Controller.Edit(id, vm);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _apiClientMock.Verify(x => x.UpdateUser(id, It.IsAny<UpdateUserForAdminDto>()), Times.Once);
        }



        [Fact]
        public async Task Edit_Post_ApiThrows_ShouldReturnViewWithError()
        {
            // Arrange
            var id = Guid.NewGuid();
            var vm = new UpdateUserForAdminVm
            {
                Id = id,
                FullName = "Error Case",
                Email = "john@example.com",
                Roles = new List<string> { "User" }
            };

            _apiClientMock
                .Setup(x => x.UpdateUser(id, It.IsAny<UpdateUserForAdminDto>()))
                .ThrowsAsync(new ApiBadRequestException("Validation failed"));

            // Act
            var result = await Controller.Edit(id, vm);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var returnedVm = viewResult.Model.Should().BeAssignableTo<UpdateUserForAdminVm>().Subject;

            returnedVm.Email.Should().Be(vm.Email);
            returnedVm.AvailableRoles.Should().ContainKeys("User", "Admin");

            _apiClientMock.Verify(x => x.UpdateUser(id, It.IsAny<UpdateUserForAdminDto>()), Times.Once);
        }

        [Fact]
        public async Task Edit_Post_InvalidModelState_ShouldReturnViewWithRoles()
        {
            // Arrange
            var id = Guid.NewGuid();
            var vm = new UpdateUserForAdminVm
            {
                Id = id,
                FullName = "", // Required field missing, for example
                Roles = new List<string> { "User" }
            };

            Controller.ModelState.AddModelError("FullName", "Required");

            // Act
            var result = await Controller.Edit(id, vm);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var returnedVm = viewResult.Model.Should().BeAssignableTo<UpdateUserForAdminVm>().Subject;

            returnedVm.AvailableRoles.Should().ContainKeys("User", "Admin");
            _apiClientMock.Verify(x => x.UpdateUser(It.IsAny<Guid>(), It.IsAny<UpdateUserForAdminDto>()), Times.Never);
        }

        #endregion

        #region Delete
        [Fact]
        public async Task Delete_ValidId_ShouldDeleteAndRedirectWithSuccess()
        {
            // Arrange
            var id = Guid.NewGuid();

            _apiClientMock
                .Setup(x => x.DeleteUser(id))
                .Returns(Task.CompletedTask);

            // Act
            var result = await Controller.Delete(id);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _apiClientMock.Verify(x => x.DeleteUser(id), Times.Once);
        }


        [Fact]
        public async Task Delete_ApiThrows_ShouldRedirectWithError()
        {
            // Arrange
            var id = Guid.NewGuid();

            _apiClientMock
                .Setup(x => x.DeleteUser(id))
                .ThrowsAsync(new ApiBadRequestException("Delete failed"));

            // Act
            var result = await Controller.Delete(id);

            // Assert
            result.Should().BeOfType<RedirectToActionResult>()
                .Which.ActionName.Should().Be("Index");

            _apiClientMock.Verify(x => x.DeleteUser(id), Times.Once);
        }
        #endregion
    }
}
