using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.Contact;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.ContactsControllerTests;

public class ContactsController_SubmitTests
{
    private readonly ContactsController _controller;
    private readonly Mock<IELearningApiClient> _apiClientMock;

    public ContactsController_SubmitTests()
    {
        // Arrange: mock dependencies
        _apiClientMock = new Mock<IELearningApiClient>();
        var mapperMock = new Mock<IMapper>();
        _controller = new ContactsController(_apiClientMock.Object, mapperMock.Object);

        // Set up TempData infrastructure
        var httpContext = new DefaultHttpContext();
        var tempDataProvider = new Mock<ITempDataProvider>();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        _controller.TempData = new TempDataDictionary(httpContext, tempDataProvider.Object);
    }

    [Fact]
    public async Task Submit_InvalidModel_ReturnsIndexViewWithModel()
    {
        // Arrange: invalid model state
        var contact = new ContactDto { Subject = "", Message = "" };
        _controller.ModelState.AddModelError("Subject", "Subject is required");

        // Act
        var result = await _controller.Submit(contact);

        // Assert: returns View("Index", contact)
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal("Index", viewResult.ViewName);
        Assert.Same(contact, viewResult.Model);
    }

    [Fact]
    public async Task Submit_ValidModel_RedirectsToIndexAndSetsSuccessTempData()
    {
        // Arrange: valid DTO
        var contact = new ContactDto { Subject = "Hello", Message = "World" };

        // Act
        var result = await _controller.Submit(contact);

        // Assert: redirect + success toast
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ContactsController.Index), redirect.ActionName);
        Assert.True(_controller.TempData.ContainsKey("Success"));
        Assert.Equal("Submit successfully.", _controller.TempData["Success"]);
    }

    [Fact(Skip = "Wait for integration with api")]
    public async Task Submit_ApiBadRequestException_SetsErrorTempDataAndRedirects()
    {
        // Arrange: mock API to throw 400
        var contact = new ContactDto { Subject = "Test", Message = "Msg" };
        var exception = new ApiBadRequestException("Bad request occurred");
        _apiClientMock
            .Setup(c => c.SubmitContact(contact))
            .ThrowsAsync(exception);

        // Act
        var result = await _controller.Submit(contact);

        // Assert: redirect + error toast
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ContactsController.Index), redirect.ActionName);
        Assert.True(_controller.TempData.ContainsKey("Error"));
        Assert.Equal("Bad request occurred", _controller.TempData["Error"]);
    }
}
