
using System.Net;
using AutoMapper;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Entities;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.UserServices;

public class UserService_UpdateUserAsync_UnitTests : UserService_Base_UnitTests
{
    [Fact]
    public async Task UpdateUserAsync_ValidDto_ReturnsSuccessWithUpdatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Updated User Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "456 Updated Street",
            Roles: new List<string> { "Admin", "User" }
        );

        var existingUser = new DomainUser
        {
            Id = userId,
            FullName = "Old User Name",
            DateOfBirth = DateTime.UtcNow.AddYears(-25),
            Address = "123 Old Street",
            CreatedDate = DateTime.UtcNow.AddDays(-30),
            CreatedBy = userId
        };

        var updatedUser = new DomainUser
        {
            Id = userId,
            FullName = updateUserDto.FullName,
            DateOfBirth = updateUserDto.DateOfBirth,
            Address = updateUserDto.Address,
            CreatedDate = existingUser.CreatedDate,
            CreatedBy = existingUser.CreatedBy
        };

        var userDto = new UserDto(
            Id: userId,
            FullName: updatedUser.FullName,
            DateOfBirth: updatedUser.DateOfBirth,
            Address: updatedUser.Address,
            CreatedDate: updatedUser.CreatedDate,
            CreatedBy: updatedUser.CreatedBy
        );

        var roles = new List<string> { "Admin", "User" };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(existingUser);

        _mapperMock.Setup(m => m.Map(updateUserDto, existingUser));

        _roleServiceMock.Setup(r => r.UpdateRolesAsync(userId, updateUserDto.Roles, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _userRepositoryMock.Setup(r => r.UpdateAsync(existingUser))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _mapperMock.Setup(m => m.Map<UserDto>(existingUser))
            .Returns(userDto);

        _roleServiceMock.Setup(r => r.GetRoles(userId))
            .Returns(roles);

        // Act
        var result = await _userService.UpdateUserAsync(userId, updateUserDto, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal("User updated successfully", result.Message);
        Assert.NotNull(result.Data);
        Assert.Equal(userId, result.Data.Id);
        Assert.Equal(updateUserDto.FullName, result.Data.FullName);
        Assert.Equal(updateUserDto.DateOfBirth, result.Data.DateOfBirth);
        Assert.Equal(updateUserDto.Address, result.Data.Address);
        Assert.Equal(roles, result.Data.Roles);

        // Verify method calls
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(updateUserDto, existingUser), Times.Once);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(userId, updateUserDto.Roles, It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _mapperMock.Verify(m => m.Map<UserDto>(existingUser), Times.Once);
        _roleServiceMock.Verify(r => r.GetRoles(userId), Times.Once);
    }

    [Fact]
    public async Task UpdateUserAsync_UserNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateUserDto = new UpdateUserForAdminDto(
            FullName: "Updated User Name",
            DateOfBirth: DateTime.UtcNow.AddYears(-30),
            Address: "456 Updated Street",
            Roles: new List<string> { "User" }
        );

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((DomainUser)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _userService.UpdateUserAsync(userId, updateUserDto, CancellationToken.None)
        );

        Assert.Equal("User not found.", exception.Message);

        // Verify that repository was called but other services were not
        _userRepositoryMock.Verify(r => r.GetByIdAsync(userId), Times.Once);
        _mapperMock.Verify(m => m.Map(It.IsAny<UpdateUserForAdminDto>(), It.IsAny<DomainUser>()), Times.Never);
        _roleServiceMock.Verify(r => r.UpdateRolesAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()), Times.Never);
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<DomainUser>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

   

}