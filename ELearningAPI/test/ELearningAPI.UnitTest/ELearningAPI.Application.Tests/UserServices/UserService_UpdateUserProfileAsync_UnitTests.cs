using System.Net;
using AutoMapper;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_UpdateUserProfileAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task UpdateUserProfileAsync_ValidDto_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateProfileDto = new UpdateProfileDto(
            FullName: "Updated Profile Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "789 Profile Street"
        );

        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Old Profile Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Old Profile Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId)
            .Returns(userId);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _mapperMock.Setup(m => m.Map(updateProfileDto, existingUser));

        _userRepositoryMock.Setup(r => r.UpdateAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _userService.UpdateUserProfileAsync(updateProfileDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User profile updated successfully", result.Message);

        // Verify method calls
        _currentUserServiceMock.Verify(c => c.UserId, Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(updateProfileDto, existingUser), Times.Once);
        _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_UnauthenticatedUser_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var updateProfileDto = new UpdateProfileDto(
            FullName: "Updated Profile Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "789 Profile Street"
        );

        _currentUserServiceMock.Setup(c => c.UserId)
            .Returns((Guid?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _userService.UpdateUserProfileAsync(updateProfileDto, CancellationToken.None)
        );

        Assert.Equal("User not authenticated", exception.Message);

        // Verify that repository and other services were not called
        _userRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _mapperMock.Verify(m => m.Map(It.IsAny<UpdateProfileDto>(), It.IsAny<DomainUser>()), Times.Never);
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_UserNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateProfileDto = new UpdateProfileDto(
            FullName: "Updated Profile Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-28),
            Address: "789 Profile Street"
        );

        _currentUserServiceMock.Setup(c => c.UserId)
            .Returns(userId);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((DomainUser)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _userService.UpdateUserProfileAsync(updateProfileDto, CancellationToken.None)
        );

        Assert.Equal("User not found.", exception.Message);

        // Verify that repository was called but other services were not
        _currentUserServiceMock.Verify(c => c.UserId, Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(It.IsAny<UpdateProfileDto>(), It.IsAny<DomainUser>()), Times.Never);
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_ValidDtoWithNullDateOfBirth_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateProfileDto = new UpdateProfileDto(
            FullName: "Updated Profile Name",
            DateOfBirth: null,
            Address: "789 Profile Street"
        );

        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Old Profile Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Old Profile Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId)
            .Returns(userId);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _mapperMock.Setup(m => m.Map(updateProfileDto, existingUser));

        _userRepositoryMock.Setup(r => r.UpdateAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _userService.UpdateUserProfileAsync(updateProfileDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User profile updated successfully", result.Message);

        // Verify all operations were called correctly
        _currentUserServiceMock.Verify(c => c.UserId, Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(updateProfileDto, existingUser), Times.Once);
        _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateUserProfileAsync_EmptyStringFields_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateProfileDto = new UpdateProfileDto(
            FullName: "",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: ""
        );

        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Old Profile Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Old Profile Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        _currentUserServiceMock.Setup(c => c.UserId)
            .Returns(userId);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _mapperMock.Setup(m => m.Map(updateProfileDto, existingUser));

        _userRepositoryMock.Setup(r => r.UpdateAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _userService.UpdateUserProfileAsync(updateProfileDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User profile updated successfully", result.Message);

        // Verify method calls
        _currentUserServiceMock.Verify(c => c.UserId, Times.Once);
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(updateProfileDto, existingUser), Times.Once);
        _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}