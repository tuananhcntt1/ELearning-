using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.Auth;
using WebApp.DTOs.User;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Auth;

namespace ELearningUI.UnitTest.Controllers.MyProfileControllerTests;

public class MyProfileController_ChangePasswordTests
{
    private readonly Mock<IELearningApiClient> _mockClient;
    private readonly Mock<IMapper> _mockMapper;
    private readonly MyProfileController _controller;

    public MyProfileController_ChangePasswordTests()
    {
        _mockClient = new Mock<IELearningApiClient>();
        _mockMapper = new Mock<IMapper>();

        // Map PasswordInputVm → ChangePasswordDto
        _mockMapper
            .Setup(m => m.Map<ChangePasswordDto>(It.IsAny<ChangePasswordInputVm>()))
            .Returns((ChangePasswordInputVm vm) => new ChangePasswordDto(vm.CurrentPassword!, vm.NewPassword!));

        _controller = new MyProfileController(_mockClient.Object, _mockMapper.Object);

        // Initialize TempData to avoid NullReference in NotifySuccess/NotifyError :contentReference[oaicite:0]{index=0}
        _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
    }

    [Fact]
    public async Task ChangePassword_Get_ShouldReturnViewWithUsername()
    {
        // Arrange
        var dto = new UserDto(
            Id: Guid.NewGuid(),
            UserName: "alice",
            Email: null,
            FullName: null,
            DateOfBirth: null,
            Address: null
        );
        _mockClient.Setup(c => c.GetMyProfile()).ReturnsAsync(dto);

        // Act
        var result = await _controller.ChangePassword();

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        var vm = Assert.IsType<ChangePasswordInputVm>(view.Model);
        Assert.Equal("alice", vm.Username);
        Assert.Empty(vm.CurrentPassword);
        Assert.Empty(vm.NewPassword);
        Assert.Empty(vm.ConfirmPassword);
    }

    [Fact]
    public async Task ChangePassword_Post_WithValidModel_ShouldRedirectToIndexAndSetSuccessToast()
    {
        // Arrange
        var vm = new ChangePasswordInputVm
        {
            Username = "bob",
            CurrentPassword = "OldPass123!",
            NewPassword = "NewPass123!",
            ConfirmPassword = "NewPass123!",
        };

        // Expect ChangePasswordDto constructed from vm
        _mockClient
            .Setup(c =>
                c.ChangePassword(
                    It.Is<ChangePasswordDto>(d =>
                        d.CurrentPassword == vm.CurrentPassword && d.NewPassword == vm.NewPassword
                    )
                )
            )
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.ChangePassword(vm);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(_controller.Index), redirect.ActionName);

        // Success toast set
        Assert.Equal("Password changed successfully.", _controller.TempData["Success"]);
        Assert.True(_controller.ModelState.IsValid);
    }

    [Fact]
    public async Task ChangePassword_Post_WhenApiBadRequest_ShouldReturnViewAndAddModelError()
    {
        // Arrange
        var vm = new ChangePasswordInputVm
        {
            Username = "charlie",
            CurrentPassword = "wrong",
            NewPassword = "NewPass123!",
            ConfirmPassword = "NewPass123!",
        };

        _mockClient
            .Setup(c => c.ChangePassword(It.IsAny<ChangePasswordDto>()))
            .ThrowsAsync(new ApiBadRequestException());

        // Act
        var result = await _controller.ChangePassword(vm);

        // Assert: renders same view/model
        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(vm, view.Model);

        // Error toast set
        Assert.Equal("Failed to change your password.", _controller.TempData["Error"]);

        // ModelState must contain an error on "CurrentPassword"
        Assert.False(_controller.ModelState.IsValid);
        Assert.True(_controller.ModelState.ContainsKey(nameof(vm.CurrentPassword)));

        var errors = _controller.ModelState[nameof(vm.CurrentPassword)].Errors;
        Assert.Single(errors);
        Assert.Contains("Current password is incorrect", errors[0].ErrorMessage);
    }

    [Fact]
    public async Task ChangePassword_Post_WhenUnhandledException_ShouldPropagate()
    {
        // Arrange
        var vm = new ChangePasswordInputVm
        {
            Username = "dave",
            CurrentPassword = "any",
            NewPassword = "NewPass123!",
            ConfirmPassword = "NewPass123!",
        };

        _mockClient
            .Setup(c => c.ChangePassword(It.IsAny<ChangePasswordDto>()))
            .ThrowsAsync(new InvalidOperationException("Something went wrong"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.ChangePassword(vm));
    }
}
