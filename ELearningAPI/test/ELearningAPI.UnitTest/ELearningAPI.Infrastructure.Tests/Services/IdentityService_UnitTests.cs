using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Services.Tests;
public class IdentityService_UnitTests
{
  private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
  private readonly IdentityService _service;

  public IdentityService_UnitTests()
  {
    _userManagerMock = new Mock<UserManager<ApplicationUser>>(
        Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null
    );
    _service = new IdentityService(_userManagerMock.Object);
  }

  [Fact]
  public async Task GetUserByIdAsync_UserExists_ReturnsRegisterDto()
  {
    var userId = Guid.NewGuid();
    var user = new ApplicationUser { Id = userId, UserName = "test", Email = "test@test.com", PasswordHash = "hash" };
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);

    var result = await _service.GetUserByIdAsync(userId);

    Assert.NotNull(result);
    Assert.Equal(user.UserName, result.Username);
    Assert.Equal(user.Email, result.Email);
    Assert.Equal(user.PasswordHash, result.Password);
  }

  [Fact]
  public async Task GetUserByIdAsync_UserNotFound_ReturnsNull()
  {
    var userId = Guid.NewGuid();
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync((ApplicationUser)null);

    var result = await _service.GetUserByIdAsync(userId);

    Assert.Null(result);
  }

  [Fact]
  public async Task SetLockoutAsync_UserExists_SetsLockout()
  {
    var userId = Guid.NewGuid();
    var user = new ApplicationUser { Id = userId };
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
    _userManagerMock.Setup(m => m.SetLockoutEnabledAsync(user, true)).ReturnsAsync(IdentityResult.Success);
    _userManagerMock.Setup(m => m.SetLockoutEndDateAsync(user, It.IsAny<DateTimeOffset>())).ReturnsAsync(IdentityResult.Success);

    await _service.SetLockoutAsync(userId, true, DateTimeOffset.UtcNow);

    _userManagerMock.Verify(m => m.SetLockoutEnabledAsync(user, true), Times.Once);
    _userManagerMock.Verify(m => m.SetLockoutEndDateAsync(user, It.IsAny<DateTimeOffset>()), Times.Once);
  }

  [Fact]
  public async Task SetLockoutAsync_UserNotFound_ThrowsNotFoundException()
  {
    var userId = Guid.NewGuid();
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync((ApplicationUser)null);

    await Assert.ThrowsAsync<NotFoundException>(() => _service.SetLockoutAsync(userId, true, DateTimeOffset.UtcNow));
  }

  [Fact]
  public async Task DeleteUserAsync_UserNotFound_ReturnsErrorResponse()
  {
    var userId = Guid.NewGuid();
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync((ApplicationUser)null);

    var result = await _service.DeleteUserAsync(userId);

    Assert.False(result.IsSuccess);
    Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
  }

  [Fact]
  public async Task DeleteUserAsync_UserWithRoles_DeletesUserAndRemovesRoles()
  {
    var userId = Guid.NewGuid();
    var user = new ApplicationUser { Id = userId };
    var roles = new List<string> { "Admin" };
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
    _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(roles);
    _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, roles)).ReturnsAsync(IdentityResult.Success);
    _userManagerMock.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Success);

    var result = await _service.DeleteUserAsync(userId);

    Assert.True(result.IsSuccess);
    Assert.Equal("User deleted from Identity.", result.Message);
  }

  [Fact]
  public async Task DeleteUserAsync_RemoveRolesFails_ReturnsErrorResponse()
  {
    var userId = Guid.NewGuid();
    var user = new ApplicationUser { Id = userId };
    var roles = new List<string> { "Admin" };
    var identityError = new IdentityError { Description = "Remove failed" };
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
    _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(roles);
    _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, roles)).ReturnsAsync(IdentityResult.Failed(identityError));

    var result = await _service.DeleteUserAsync(userId);

    Assert.False(result.IsSuccess);
    Assert.Contains("Failed to remove roles", result.Message);
  }

  [Fact]
  public async Task DeleteUserAsync_DeleteFails_ReturnsErrorResponse()
  {
    var userId = Guid.NewGuid();
    var user = new ApplicationUser { Id = userId };
    var roles = new List<string>();
    var identityError = new IdentityError { Description = "Delete failed" };
    _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
    _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(roles);
    _userManagerMock.Setup(m => m.DeleteAsync(user)).ReturnsAsync(IdentityResult.Failed(identityError));

    var result = await _service.DeleteUserAsync(userId);

    Assert.False(result.IsSuccess);
    Assert.Contains("Failed to delete user", result.Message);
  }
}