using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Security.Claims;
using WebApp.Consts;
using WebApp.Controllers;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.AuthControllerTests;

public class AuthController_LogoutTests : ControllerTestBase<AuthController>
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly AuthController _controller;

    public AuthController_LogoutTests()
        : base(mapper =>
        {
            var mockAuthService = new Mock<IAuthService>();
            var mockApiClient = new Mock<IELearningApiClient>();
            var ctrl = new AuthController(mockAuthService.Object, mockApiClient.Object, mapper)
            {
                TempData = new TempDataDictionary(
                    new DefaultHttpContext(),
                    new Mock<ITempDataProvider>().Object)
            };
            return ctrl;
        })
    {
        _mockAuthService = new Mock<IAuthService>();
        _controller = new AuthController(_mockAuthService.Object, new Mock<IELearningApiClient>().Object, Mapper)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            },
            TempData = new TempDataDictionary(
                new DefaultHttpContext(),
                new Mock<ITempDataProvider>().Object)
        };
        // Stub UrlHelper globally for RedirectToAction
        _controller.Url = new Mock<IUrlHelper>().Object;
    }

    [Fact]
    public async Task Logout_WhenUserNotAuthenticated_RedirectsToLoginWithError()
    {
        // Arrange
        var context = new DefaultHttpContext();
        _controller.ControllerContext.HttpContext = context;
        _controller.TempData = new TempDataDictionary(
            context, new Mock<ITempDataProvider>().Object);

        // Act
        var result = await _controller.Logout();

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Null(redirect.ControllerName);
        Assert.Equal("You are not logged in.", _controller.TempData["Error"]);
    }

    [Fact]
    public async Task Logout_WhenAuthenticatedButNoRefreshToken_RedirectsToLoginWithError()
    {
        // Arrange
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "user1") },
            CookieAuthenticationDefaults.AuthenticationScheme);
        var user = new ClaimsPrincipal(identity);
        var context = new DefaultHttpContext { User = user };
        _controller.ControllerContext.HttpContext = context;
        _controller.TempData = new TempDataDictionary(
            context, new Mock<ITempDataProvider>().Object);

        // Act
        var result = await _controller.Logout();

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Null(redirect.ControllerName);
        Assert.Equal("You are not logged in.", _controller.TempData["Error"]);
    }

    [Fact]
    public async Task Logout_WhenLogoutSucceeds_RedirectsToLoginWithSuccess()
    {
        // Arrange
        var refreshToken = "rt-token";
        var identity = new ClaimsIdentity(
            new[] {
                new Claim(ClaimTypes.Name, "user1"),
                new Claim(AuthConsts.RefreshTokenClaimName, refreshToken)
            },
            CookieAuthenticationDefaults.AuthenticationScheme);
        var user = new ClaimsPrincipal(identity);

        _mockAuthService
            .Setup(s => s.Logout(refreshToken))
            .Returns(Task.CompletedTask);

        var mockSignOut = new Mock<IAuthenticationService>();
        mockSignOut
            .Setup(s => s.SignOutAsync(
                It.IsAny<HttpContext>(),
                CookieAuthenticationDefaults.AuthenticationScheme,
                It.IsAny<AuthenticationProperties>()))
            .Returns(Task.CompletedTask);

        var services = new Mock<IServiceProvider>();
        services
            .Setup(s => s.GetService(typeof(IAuthenticationService)))
            .Returns(mockSignOut.Object);

        var context = new DefaultHttpContext
        {
            User = user,
            RequestServices = services.Object
        };
        _controller.ControllerContext.HttpContext = context;
        _controller.TempData = new TempDataDictionary(
            context, new Mock<ITempDataProvider>().Object);

        // Act
        var result = await _controller.Logout();

        // Assert
        _mockAuthService.Verify(s => s.Logout(refreshToken), Times.Once);
        mockSignOut.Verify(s => s.SignOutAsync(
            It.IsAny<HttpContext>(),
            CookieAuthenticationDefaults.AuthenticationScheme,
            It.IsAny<AuthenticationProperties>()), Times.Once);
        Assert.Equal("You have been logged out.", _controller.TempData["Success"]);
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.Null(redirect.ControllerName);
    }

    [Fact]
    public async Task Logout_WhenApiThrowsBadRequest_RedirectsToHomeWithError()
    {
        // Arrange
        var refreshToken = "rt-token";
        var identity = new ClaimsIdentity(
            new[] {
                new Claim(ClaimTypes.Name, "user1"),
                new Claim(AuthConsts.RefreshTokenClaimName, refreshToken)
            },
            CookieAuthenticationDefaults.AuthenticationScheme);
        var user = new ClaimsPrincipal(identity);
        var context = new DefaultHttpContext { User = user };
        _controller.ControllerContext.HttpContext = context;
        _controller.TempData = new TempDataDictionary(
            context, new Mock<ITempDataProvider>().Object);

        _mockAuthService
            .Setup(s => s.Logout(refreshToken))
            .ThrowsAsync(new ApiBadRequestException("BadLogout"));

        // Act
        var result = await _controller.Logout();

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Equal("Failed to log out. BadLogout", _controller.TempData["Error"]);
    }

    [Fact]
    public async Task Logout_WhenApiThrowsUnauthorized_RedirectsToHomeWithError()
    {
        // Arrange
        var refreshToken = "rt-token";
        var identity = new ClaimsIdentity(
            new[] {
                new Claim(ClaimTypes.Name, "user1"),
                new Claim(AuthConsts.RefreshTokenClaimName, refreshToken)
            },
            CookieAuthenticationDefaults.AuthenticationScheme);
        var user = new ClaimsPrincipal(identity);
        var context = new DefaultHttpContext { User = user };
        _controller.ControllerContext.HttpContext = context;
        _controller.TempData = new TempDataDictionary(
            context, new Mock<ITempDataProvider>().Object);

        _mockAuthService
            .Setup(s => s.Logout(refreshToken))
            .ThrowsAsync(new ApiUnauthorizedException("UnAuth"));

        // Act
        var result = await _controller.Logout();

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Equal("Failed to log out. UnAuth", _controller.TempData["Error"]);
    }
}
