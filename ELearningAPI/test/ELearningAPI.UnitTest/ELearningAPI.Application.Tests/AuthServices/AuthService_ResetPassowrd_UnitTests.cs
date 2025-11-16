using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Moq;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.AuthServices
{
    public class AuthService_ResetPassowrd_UnitTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<SignInManager<ApplicationUser>> _signInManagerMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEmailService> _emailServiceMock;
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private readonly Mock<IOptions<FrontendSettings>> _frontendSettingsMock;

        private readonly IAuthService _authService;
        private readonly ApplicationUser _testUser;
        private readonly string _userId = "b918bbaf-6bc9-4984-88ac-939c5c19c6a9";

        public AuthService_ResetPassowrd_UnitTests()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object,
                null, null, null, null, null, null, null, null
            );

            _signInManagerMock = new Mock<SignInManager<ApplicationUser>>(
                _userManagerMock.Object,
                Mock.Of<IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
                null, null, null, null
            );

            _configMock = new Mock<IConfiguration>();
            _configMock.Setup(x => x["Jwt:Key"]).Returns("YourSuperSecretKey123!@fdsafasdfsdaf#$%^&*()");
            _configMock.Setup(x => x["Jwt:Issuer"]).Returns("https://localhost");

            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _emailServiceMock = new Mock<IEmailService>();
            _emailTemplateServiceMock = new Mock<IEmailTemplateService>();
            _frontendSettingsMock = new Mock<IOptions<FrontendSettings>>();
            _frontendSettingsMock.Setup(x => x.Value).Returns(new FrontendSettings
            {
                BaseUrl = "http://localhost:8010"
            });

            _testUser = new ApplicationUser
            {
                Id = Guid.Parse(_userId),
                UserName = "testuser@example.com",
                Email = "testuser@example.com",
            };

            _authService = new AuthService(
                _userManagerMock.Object,
                _signInManagerMock.Object,
                _unitOfWorkMock.Object,
                _configMock.Object,
                _frontendSettingsMock.Object,
                _emailServiceMock.Object,
                _emailTemplateServiceMock.Object
            );
        }
    }
}
