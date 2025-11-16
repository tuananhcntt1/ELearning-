using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ELearningAPI.Domain.Enums;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;
using ELearningAPI.Application.Exceptions;

namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Services.Tests;

public class IdentityRoleService_UnitTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly IdentityRoleService _service;

    public IdentityRoleService_UnitTests()
    {
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null
        );
        _service = new IdentityRoleService(_userManagerMock.Object);
    }

    [Fact]
    public void IsUserInRole_UserExistsAndInRole_ReturnsTrue()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var users = new List<ApplicationUser> { user }.AsQueryable();

        _userManagerMock.Setup(m => m.Users).Returns(users);
        _userManagerMock.Setup(m => m.IsInRoleAsync(user, "Admin")).ReturnsAsync(true);

        var result = _service.IsUserInRole(userId, "Admin");

        Assert.True(result);
    }

    [Fact]
    public void IsUserInRole_UserNotFound_ReturnsFalse()
    {
        var userId = Guid.NewGuid();
        _userManagerMock.Setup(m => m.Users).Returns(new List<ApplicationUser>().AsQueryable());

        var result = _service.IsUserInRole(userId, "Admin");

        Assert.False(result);
    }

    [Fact]
    public void GetRoles_UserExists_ReturnsRoles()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var roles = new List<string> { "Admin", "User" };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(roles);

        var result = _service.GetRoles(userId);

        Assert.Equal(roles, result);
    }

    [Fact]
    public void GetRoles_UserNotFound_ReturnsEmpty()
    {
        var userId = Guid.NewGuid();
        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync((ApplicationUser)null);

        var result = _service.GetRoles(userId);

        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateRolesAsync_InvalidRole_ThrowsValidationException()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var invalidRoles = new List<string> { "InvalidRole" };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);

        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.UpdateRolesAsync(userId, invalidRoles, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateRolesAsync_RemoveRolesFails_ThrowsApplicationException()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var newRoles = new List<string> { UserRole.User.ToString() };
        var currentRoles = new List<string> { UserRole.Admin.ToString() };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(currentRoles);
        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, currentRoles))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Remove failed" }));

        await Assert.ThrowsAsync<ApplicationException>(() =>
            _service.UpdateRolesAsync(userId, newRoles, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateRolesAsync_AddRolesFails_ThrowsApplicationException()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var newRoles = new List<string> { UserRole.User.ToString() };
        var currentRoles = new List<string> { UserRole.Admin.ToString() };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(currentRoles);
        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, currentRoles)).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(m => m.AddToRolesAsync(user, newRoles))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Add failed" }));

        await Assert.ThrowsAsync<ApplicationException>(() =>
            _service.UpdateRolesAsync(userId, newRoles, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateRolesAsync_Success()
    {
        var userId = Guid.NewGuid();
        var user = new ApplicationUser { Id = userId };
        var newRoles = new List<string> { UserRole.User.ToString() };
        var currentRoles = new List<string> { UserRole.Admin.ToString() };

        _userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(currentRoles);
        _userManagerMock.Setup(m => m.RemoveFromRolesAsync(user, currentRoles)).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(m => m.AddToRolesAsync(user, newRoles)).ReturnsAsync(IdentityResult.Success);

        // Should not throw
        await _service.UpdateRolesAsync(userId, newRoles, CancellationToken.None);
    }
}