using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.ContactsControllerTests;

public class ContactsController_IndexTests
{
    private readonly ContactsController _controller;

    public ContactsController_IndexTests()
    {
        // Arrange: inject mocked dependencies
        var apiClientMock = new Mock<IELearningApiClient>();
        var mapperMock = new Mock<IMapper>();

        _controller = new ContactsController(
            apiClientMock.Object,
            mapperMock.Object
        );
    }

    [Fact]
    public void Index_Returns_ViewResult()
    {
        // Act
        var result = _controller.Index();

        // Assert: it’s a ViewResult
        var viewResult = Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void Index_ViewResult_HasDefaultViewName_AndNullModel()
    {
        // Act
        var result = _controller.Index();
        var viewResult = Assert.IsType<ViewResult>(result);

        // Assert: default view name (empty or null)
        Assert.True(string.IsNullOrEmpty(viewResult.ViewName));

        // Assert: no model was passed
        Assert.Null(viewResult.Model);
    }
}
