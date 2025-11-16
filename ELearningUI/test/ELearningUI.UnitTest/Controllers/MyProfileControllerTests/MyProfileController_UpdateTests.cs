using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebApp.Controllers;
using WebApp.DTOs.User;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.MyProfile;

namespace ELearningUI.UnitTest.Controllers.MyProfileControllerTests;

public class MyProfileController_UpdateTests
{
    private readonly Mock<IELearningApiClient> _mockClient;
    private readonly Mock<IMapper> _mockMapper;
    private readonly MyProfileController _controller;

    public MyProfileController_UpdateTests()
    {
        _mockClient = new Mock<IELearningApiClient>();
        _mockMapper = new Mock<IMapper>();
        _controller = new MyProfileController(_mockClient.Object, _mockMapper.Object);

        _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
    }

    [Fact]
    public async Task Update_Get_ShouldReturnViewWithModel()
    {
        var userDto = new UserDto(
            Id: Guid.NewGuid(),
            UserName: "johndoe",
            Email: "john@example.com",
            FullName: "John Doe",
            DateOfBirth: new DateTime(1990, 5, 20),
            Address: "123 Main St"
        );
        _mockClient.Setup(c => c.GetMyProfile()).ReturnsAsync(userDto);

        var result = await _controller.Update();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<MyProfileInputVm>(viewResult.Model);
        Assert.Equal(userDto.UserName, model.Username);
        Assert.Equal(userDto.Email, model.Email);
        Assert.Equal(userDto.FullName, model.FullName);
        Assert.Equal(userDto.DateOfBirth, model.DateOfBirth);
        Assert.Equal(userDto.Address, model.Address);
    }

    [Fact]
    public async Task Update_Post_WithValidModel_ShouldRedirectToIndex()
    {
        var inputVm = new MyProfileInputVm
        {
            Username = "johndoe",
            Email = "john@example.com",
            FullName = "John Doe",
            DateOfBirth = new DateTime(1990, 5, 20),
            Address = "123 Main St",
        };
        var updateDto = new UpdateProfileDto(inputVm.FullName!, inputVm.DateOfBirth, inputVm.Address!);

        _mockMapper.Setup(m => m.Map<UpdateProfileDto>(inputVm)).Returns(updateDto);
        _mockClient.Setup(c => c.UpdateMyProfile(updateDto)).Returns(Task.CompletedTask);

        var result = await _controller.Update(inputVm);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public async Task Update_Post_WhenApiBadRequest_ShouldReturnViewWithSameModel()
    {
        // Arrange
        var inputVm = new MyProfileInputVm
        {
            Username = "johndoe",
            Email = "john@example.com",
            FullName = "John Doe",
            DateOfBirth = new DateTime(1990, 5, 20),
            Address = "123 Main St",
        };
        var updateDto = new UpdateProfileDto(inputVm.FullName!, inputVm.DateOfBirth, inputVm.Address!);
        var errors = new Dictionary<string, List<string>>
        {
            {
                "FullName",
                new List<string> { "Required" }
            },
        };

        _mockMapper.Setup(m => m.Map<UpdateProfileDto>(inputVm)).Returns(updateDto);
        _mockClient
            .Setup(c => c.UpdateMyProfile(updateDto))
            .ThrowsAsync(new ApiBadRequestException("Bad request", errors));

        // Act
        var result = await _controller.Update(inputVm);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(inputVm, viewResult.Model);

        Assert.False(_controller.ModelState.IsValid);
        Assert.True(_controller.ModelState.ContainsKey(nameof(inputVm.FullName)));
    }
}
