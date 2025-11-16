using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Moq;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.CurrentUserServiceTests
{
    public class CurrentUserServiceTests
    {
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private readonly CurrentUserService _currentUserService;

        public CurrentUserServiceTests()
        {
            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _currentUserService = new CurrentUserService(_httpContextAccessorMock.Object);
        }

        [Fact]
        public void UserId_ReturnsGuid_WhenUserIdClaimExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        };

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            // Act
            var result = _currentUserService.UserId;

            // Assert
            Assert.Equal(userId, result);
        }

        [Fact]
        public void UserId_ReturnsNull_WhenUserIdClaimMissing()
        {
            // Arrange
            var identity = new ClaimsIdentity(); // no claims
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            // Act
            var result = _currentUserService.UserId;

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Roles_ReturnsRoleList_WhenRoleClaimsExist()
        {
            // Arrange
            var roles = new[] { "Admin", "User" };
            var claims = roles.Select(r => new Claim(ClaimTypes.Role, r)).ToList();

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            // Act
            var result = _currentUserService.Roles;

            // Assert
            Assert.Equal(roles, result);
        }

        [Fact]
        public void Roles_ReturnsEmpty_WhenNoRoleClaimsExist()
        {
            // Arrange
            var identity = new ClaimsIdentity(); // No roles
            var principal = new ClaimsPrincipal(identity);
            var context = new DefaultHttpContext { User = principal };

            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(context);

            // Act
            var result = _currentUserService.Roles;

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void UserIdAndRoles_ReturnsNullAndEmpty_WhenHttpContextIsNull()
        {
            // Arrange
            _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext)null);

            // Act
            var userId = _currentUserService.UserId;
            var roles = _currentUserService.Roles;

            // Assert
            Assert.Null(userId);
            Assert.Empty(roles);
        }
    }
}
