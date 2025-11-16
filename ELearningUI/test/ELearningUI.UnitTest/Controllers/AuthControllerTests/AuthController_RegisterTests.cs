using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Auth;

namespace ELearningUI.UnitTest.Controllers.AuthControllerTests;

public class AuthController_RegisterTests : ControllerTestBase<AuthController>
{
    private readonly Mock<IELearningApiClient> _mockApiClient;
    private readonly Mock<IAuthService> _mockAuthService;

    public AuthController_RegisterTests()
        : base(mapper =>
        {
            var mockAuthService = new Mock<IAuthService>();
            var mockApiClient = new Mock<IELearningApiClient>();
            var controller = new AuthController(mockAuthService.Object, mockApiClient.Object, mapper);

            // Proper TempData setup
            controller.TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                new Mock<ITempDataProvider>().Object
            );

            return controller;
        })
    {
        // Save reference to actual injected mock for use in tests
        _mockApiClient = new Mock<IELearningApiClient>();
        _mockAuthService = new Mock<IAuthService>();
        Controller = new AuthController(_mockAuthService.Object, _mockApiClient.Object, Mapper)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object),
        };
    }

    [Fact]
    public void RegisterGet_WhenCalled_ReturnsRegisterView()
    {
        var result = Controller.Register();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task RegisterPost_WhenInputIsValid_ReturnsRedirectToLoginWithSuccessMessage()
    {
        // Arrange
        var viewModel = new RegisterInputVm
        {
            Username = "test",
            Email = "test@example.com",
            Password = "Pass123!",
            ConfirmPassword = "Pass123!",
        };

        _mockApiClient.Setup(x => x.RegisterUser(It.IsAny<RegisterDto>())).ReturnsAsync(Guid.NewGuid());

        // Act
        var result = await Controller.Register(viewModel);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("CompleteRegistration", redirect.ActionName);
    }

    [Fact]
    public async Task RegisterPost_WhenApiThrowsBadRequest_ReturnsRegisterViewWithErrorMessage()
    {
        // Arrange
        var viewModel = new RegisterInputVm
        {
            Username = "test",
            Email = "bademail",
            Password = "123",
            ConfirmPassword = "123",
        };

        _mockApiClient
            .Setup(x => x.RegisterUser(It.IsAny<RegisterDto>()))
            .ThrowsAsync(new ApiBadRequestException("Invalid email"));

        // Act
        var result = await Controller.Register(viewModel);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Failed to register user. Invalid email", Controller.TempData["Error"]);
        Assert.Equal(viewModel, view.Model);
    }
}
