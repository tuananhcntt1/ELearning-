using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Auth;

namespace ELearningUI.UnitTest.Controllers.AuthControllerTests;

public class AuthController_LoginTests : ControllerTestBase<AuthController>
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly AuthController _controller;

    public AuthController_LoginTests()
        : base(mapper =>
        {
            var mockAuthService = new Mock<IAuthService>();
            var mockApiClient = new Mock<IELearningApiClient>();
            var controller = new AuthController(mockAuthService.Object, mockApiClient.Object, mapper)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object),
            };
            return controller;
        })
    {
        _mockAuthService = new Mock<IAuthService>();
        _controller = new AuthController(_mockAuthService.Object, new Mock<IELearningApiClient>().Object, Mapper)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            TempData = new TempDataDictionary(new DefaultHttpContext(), new Mock<ITempDataProvider>().Object),
        };
    }

    // === GET Login ===

    [Fact]
    public void LoginGet_UserNotAuthenticated_ReturnsViewWithReturnUrl()
    {
        // Arrange
        var returnUrl = "/test-path";
        var ctx = new DefaultHttpContext();
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        // Act
        var result = _controller.Login(returnUrl);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(returnUrl, view.ViewData["ReturnUrl"]);
        Assert.Null(_controller.TempData["Error"]);
    }

    [Fact]
    public void LoginGet_WithMessage_SetsTempDataErrorAndReturnsView()
    {
        // Arrange
        var msg = "Session expired";
        var ctx = new DefaultHttpContext();
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        // Act
        var result = _controller.Login("", msg);

        // Assert
        Assert.IsType<ViewResult>(result);
        Assert.Equal(msg, _controller.TempData["Error"]);
    }

    [Fact]
    public void LoginGet_UserAuthenticated_RedirectsToHome()
    {
        // Arrange
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "user1") },
            CookieAuthenticationDefaults.AuthenticationScheme
        );
        var user = new ClaimsPrincipal(identity);
        var ctx = new DefaultHttpContext { User = user };
        _controller.ControllerContext.HttpContext = ctx;

        // Act
        var result = _controller.Login();

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
    }

    [Fact]
    public void LoginGet_IdentityNull_ReturnsViewWithReturnUrl()
    {
        // Arrange
        var returnUrl = "/foo";
        var ctx = new DefaultHttpContext();
        var mockUser = new Mock<ClaimsPrincipal>();
        mockUser.Setup(u => u.Identity).Returns((System.Security.Principal.IIdentity)null);
        ctx.User = mockUser.Object;
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        // Act
        var result = _controller.Login(returnUrl);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(returnUrl, view.ViewData["ReturnUrl"]);
    }

    // === POST Login ===

    [Fact]
    public async Task LoginPost_WithValidCredentialsAndLocalReturnUrl_RedirectsToReturnUrl()
    {
        // Arrange
        var returnUrl = "/dashboard";
        var vm = new LoginInputVm { Username = "test", Password = "Pass123!" };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "test") },
                CookieAuthenticationDefaults.AuthenticationScheme
            )
        );

        _mockAuthService.Setup(x => x.Login(It.IsAny<LoginDto>())).ReturnsAsync(principal);

        var mockAuthSvc = new Mock<IAuthenticationService>();
        mockAuthSvc
            .Setup(x =>
                x.SignInAsync(
                    It.IsAny<HttpContext>(),
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    It.IsAny<AuthenticationProperties>()
                )
            )
            .Returns(Task.CompletedTask);

        var sp = new Mock<IServiceProvider>();
        sp.Setup(s => s.GetService(typeof(IAuthenticationService))).Returns(mockAuthSvc.Object);

        var ctx = new DefaultHttpContext { RequestServices = sp.Object };
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        var urlMock = new Mock<IUrlHelper>();
        urlMock.Setup(u => u.IsLocalUrl(returnUrl)).Returns(true);
        _controller.Url = urlMock.Object;

        // Act
        var result = await _controller.Login(vm, returnUrl);

        // Assert
        var redirect = Assert.IsType<RedirectResult>(result);
        Assert.Equal(returnUrl, redirect.Url);
    }

    [Fact]
    public async Task LoginPost_WithValidCredentialsAndNonLocalReturnUrl_RedirectsToHome()
    {
        // Arrange
        var returnUrl = "http://evil.com";
        var vm = new LoginInputVm { Username = "test", Password = "Pass123!" };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "test") },
                CookieAuthenticationDefaults.AuthenticationScheme
            )
        );

        _mockAuthService.Setup(x => x.Login(It.IsAny<LoginDto>())).ReturnsAsync(principal);

        var mockAuthSvc = new Mock<IAuthenticationService>();
        mockAuthSvc
            .Setup(x =>
                x.SignInAsync(
                    It.IsAny<HttpContext>(),
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    It.IsAny<AuthenticationProperties>()
                )
            )
            .Returns(Task.CompletedTask);

        var sp = new Mock<IServiceProvider>();
        sp.Setup(s => s.GetService(typeof(IAuthenticationService))).Returns(mockAuthSvc.Object);

        var ctx = new DefaultHttpContext { RequestServices = sp.Object };
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        var urlMock = new Mock<IUrlHelper>();
        urlMock.Setup(u => u.IsLocalUrl(returnUrl)).Returns(false);
        _controller.Url = urlMock.Object;

        // Act
        var result = await _controller.Login(vm, returnUrl);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
    }

    [Fact]
    public async Task LoginPost_WithValidCredentialsNoReturnUrl_RedirectsToHome()
    {
        // Arrange
        var vm = new LoginInputVm { Username = "test", Password = "Pass123!" };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, "test") },
                CookieAuthenticationDefaults.AuthenticationScheme
            )
        );

        _mockAuthService.Setup(x => x.Login(It.IsAny<LoginDto>())).ReturnsAsync(principal);

        var mockAuthSvc = new Mock<IAuthenticationService>();
        mockAuthSvc
            .Setup(x =>
                x.SignInAsync(
                    It.IsAny<HttpContext>(),
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    It.IsAny<AuthenticationProperties>()
                )
            )
            .Returns(Task.CompletedTask);

        var sp = new Mock<IServiceProvider>();
        sp.Setup(s => s.GetService(typeof(IAuthenticationService))).Returns(mockAuthSvc.Object);

        var ctx = new DefaultHttpContext { RequestServices = sp.Object };
        _controller.ControllerContext.HttpContext = ctx;
        _controller.TempData = new TempDataDictionary(ctx, new Mock<ITempDataProvider>().Object);

        // stub Url so RedirectToAction doesn’t try to resolve IUrlHelperFactory
        _controller.Url = new Mock<IUrlHelper>().Object;

        // Act
        var result = await _controller.Login(vm);

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
    }

    [Fact]
    public async Task LoginPost_WhenApiThrowsBadRequest_ReturnsLoginViewWithError()
    {
        // Arrange
        var vm = new LoginInputVm { Username = "bad", Password = "badpass" };
        _mockAuthService
            .Setup(x => x.Login(It.IsAny<LoginDto>()))
            .ThrowsAsync(new ApiBadRequestException("Invalid credentials"));

        // Act
        var result = await _controller.Login(vm);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(vm, view.Model);
        Assert.Equal("Failed to log in. Invalid credentials", _controller.TempData["Error"]);
    }

    [Fact]
    public async Task LoginPost_WhenApiThrowsUnauthorized_ReturnsLoginViewWithError()
    {
        // Arrange
        var vm = new LoginInputVm { Username = "test", Password = "wrongpass" };
        _mockAuthService
            .Setup(x => x.Login(It.IsAny<LoginDto>()))
            .ThrowsAsync(new ApiUnauthorizedException("Unauthorized"));

        // Act
        var result = await _controller.Login(vm);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(vm, view.Model);
        Assert.Equal("Failed to log in. Unauthorized", _controller.TempData["Error"]);
    }
}
