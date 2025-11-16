using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApp.Controllers;
using WebApp.ViewModels;

namespace ELearningUI.UnitTest.Controllers.StatusCodesControllerTests;

public class StatusCodesController_Tests
{
    private StatusCodesController CreateController(out DefaultHttpContext httpContext)
    {
        httpContext = new DefaultHttpContext();
        var controller = new StatusCodesController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
        return controller;
    }

    [Fact]
    public void NotFound404_SetsStatusCodeTo404_AndReturnsViewResult()
    {
        // Arrange
        var controller = CreateController(out var httpContext);

        // Act
        var result = controller.NotFound404();

        // Assert: status code
        Assert.Equal((int)HttpStatusCode.NotFound, httpContext.Response.StatusCode);
        // Assert: returns a ViewResult with default view
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.True(string.IsNullOrEmpty(viewResult.ViewName));
    }

    [Fact]
    public void Forbidden403_SetsStatusCodeTo404_AndReturnsViewResult()
    {
        // Despite its name, the implementation sets 404 :contentReference[oaicite:0]{index=0}
        var controller = CreateController(out var httpContext);

        var result = controller.Forbidden403();

        Assert.Equal((int)HttpStatusCode.NotFound, httpContext.Response.StatusCode);
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.True(string.IsNullOrEmpty(viewResult.ViewName));
    }

    [Fact]
    public void Unexpected500_ReturnsViewWithErrorVm_ModelContainsTraceIdentifier()
    {
        // Arrange: simulate a TraceIdentifier
        var controller = CreateController(out var httpContext);
        httpContext.TraceIdentifier = "TRACE-123";

        // Act
        var result = controller.Unexpected500();

        // Assert: status code remains 200
        Assert.Equal(StatusCodes.Status200OK, httpContext.Response.StatusCode);

        // Assert: returns ViewResult with an ErrorVm
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ErrorVm>(viewResult.Model);

        // Since Activity.Current is null by default, RequestId should be TraceIdentifier
        Assert.Equal("TRACE-123", model.RequestId);
    }

    [Fact]
    public void Unexpected500_HasResponseCacheAttribute_NoStoreDurationZero()
    {
        // Use reflection to verify the [ResponseCache] settings :contentReference[oaicite:1]{index=1}
        var method = typeof(StatusCodesController)
                     .GetMethod(nameof(StatusCodesController.Unexpected500));
        var attr = method
                   .GetCustomAttributes(typeof(ResponseCacheAttribute), inherit: false)
                   .Cast<ResponseCacheAttribute>()
                   .Single();

        Assert.Equal(0, attr.Duration);
        Assert.Equal(ResponseCacheLocation.None, attr.Location);
        Assert.True(attr.NoStore);
    }

    [Fact]
    public void Unexpected500_UsesActivityCurrentId_WhenActivityIsActive()
    {
        // Arrange
        var controller = CreateController(out var httpContext);
        // Give TraceIdentifier a different value so we know which branch wins
        httpContext.TraceIdentifier = "TRACE-FALLBACK";

        // Start an Activity so Activity.Current?.Id != null
        var activity = new Activity("TestActivity");
        activity.Start();
        try
        {
            // Act
            var result = controller.Unexpected500();

            // Assert: should prefer Activity.Current.Id over TraceIdentifier
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ErrorVm>(viewResult.Model);
            Assert.Equal(activity.Id, model.RequestId);
        }
        finally
        {
            activity.Stop();
        }
    }
}