using System.Net;
using ELearningAPI.Application.DTOs.User;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_BanUserAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task BanUserAsync_BanUser_ReturnsSuccessWithBannedMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, true);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _userService.BanUserAsync(banUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User banned.", result.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(
                userId, 
                true, 
                It.Is<DateTimeOffset>(d => d > DateTimeOffset.UtcNow.AddYears(99))
            ), 
            Times.Once
        );
    }

    [Fact]
    public async Task BanUserAsync_UnbanUser_ReturnsSuccessWithUnbannedMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, false);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, false, null))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _userService.BanUserAsync(banUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User unbanned.", result.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId, false, null), 
            Times.Once
        );
    }

    [Fact]
    public async Task BanUserAsync_BanUserWithSpecificDate_SetsCorrectLockoutEnd()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, true);
        var beforeCall = DateTimeOffset.UtcNow.AddYears(100);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _userService.BanUserAsync(banUserDto, CancellationToken.None);

        var afterCall = DateTimeOffset.UtcNow.AddYears(100);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("User banned.", result.Message);

        // Verify that lockout end date is approximately 100 years in the future
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(
                userId, 
                true, 
                It.Is<DateTimeOffset>(d => d >= beforeCall && d <= afterCall)
            ), 
            Times.Once
        );
    }

    [Fact]
    public async Task BanUserAsync_IdentityServiceThrowsException_PropagatesException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, true);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()))
            .ThrowsAsync(new InvalidOperationException("User not found in identity system"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.BanUserAsync(banUserDto, CancellationToken.None)
        );

        Assert.Equal("User not found in identity system", exception.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()), 
            Times.Once
        );
    }

    [Fact]
    public async Task BanUserAsync_UnbanUserIdentityServiceThrowsException_PropagatesException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, false);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, false, null))
            .ThrowsAsync(new ArgumentException("Invalid user ID"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _userService.BanUserAsync(banUserDto, CancellationToken.None)
        );

        Assert.Equal("Invalid user ID", exception.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId, false, null), 
            Times.Once
        );
    }

   

    [Fact]
    public async Task BanUserAsync_DifferentUserIds_CallsCorrectUserForEach()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        var banUserDto1 = new BanUserDto(userId1, true);
        var banUserDto2 = new BanUserDto(userId2, false);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId1, true, It.IsAny<DateTimeOffset>()))
            .Returns(Task.CompletedTask);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId2, false, null))
            .Returns(Task.CompletedTask);

        // Act
        var result1 = await _userService.BanUserAsync(banUserDto1, CancellationToken.None);
        var result2 = await _userService.BanUserAsync(banUserDto2, CancellationToken.None);

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.Equal("User banned.", result1.Message);

        Assert.True(result2.IsSuccess);
        Assert.Equal("User unbanned.", result2.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId1, true, It.IsAny<DateTimeOffset>()), 
            Times.Once
        );

        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId2, false, null), 
            Times.Once
        );
    }

    [Fact]
    public async Task BanUserAsync_BanThenUnbanSameUser_WorksCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var banUserDto = new BanUserDto(userId, true);
        var unbanUserDto = new BanUserDto(userId, false);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()))
            .Returns(Task.CompletedTask);

        _identityServiceMock.Setup(i => i.SetLockoutAsync(userId, false, null))
            .Returns(Task.CompletedTask);

        // Act
        var banResult = await _userService.BanUserAsync(banUserDto, CancellationToken.None);
        var unbanResult = await _userService.BanUserAsync(unbanUserDto, CancellationToken.None);

        // Assert
        Assert.True(banResult.IsSuccess);
        Assert.Equal("User banned.", banResult.Message);

        Assert.True(unbanResult.IsSuccess);
        Assert.Equal("User unbanned.", unbanResult.Message);

        // Verify method calls
        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId, true, It.IsAny<DateTimeOffset>()), 
            Times.Once
        );

        _identityServiceMock.Verify(
            i => i.SetLockoutAsync(userId, false, null), 
            Times.Once
        );
    }
}