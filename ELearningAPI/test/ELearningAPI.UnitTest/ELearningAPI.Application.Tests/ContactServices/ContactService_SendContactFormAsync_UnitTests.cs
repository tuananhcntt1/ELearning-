using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.ContactServices
{
    public class ContactService_SendContactFormAsync_UnitTests
    {
        private readonly Mock<ILogger<ContactService>> _loggerMock = new();
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<IUserService> _userServiceMock = new();
        private readonly Mock<IEmailService> _emailServiceMock = new();
        private readonly Mock<IEmailTemplateService> _emailTemplateServiceMock = new();
        private readonly Mock<IOptions<EmailSettings>> _emailSettingsMock = new();

        private readonly ContactService _service;
        private readonly Guid _userId = Guid.NewGuid();
        private readonly EmailSettings _emailSettings = new() { CustomerSupportEmail = "duyhao301202@gmail.com" };

        public ContactService_SendContactFormAsync_UnitTests()
        {
            _emailSettingsMock.Setup(x => x.Value).Returns(_emailSettings);

            _service = new ContactService(
                _loggerMock.Object,
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _currentUserServiceMock.Object,
                _userServiceMock.Object,
                _emailServiceMock.Object,
                _emailTemplateServiceMock.Object,
                _emailSettingsMock.Object
            );
        }

        [Fact]
        public async Task SendContactFormAsync_SuccessfulFlow_CommitsAndSendsEmail()
        {
            var contactFormDto = new ContactFormDto("Subject", "Message");
            var cancellationToken = CancellationToken.None;

            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);

            var userDto = new UserDto { UserName = "DuyHaoNguyen", Email = "duyhao301202@gmail.com" };
            var userApiResponse = ApiResponse<UserDto>.SuccessResponse(userDto);

            _userServiceMock.Setup(x => x.GetUserByIdAsync(_userId, cancellationToken))
                .ReturnsAsync(userApiResponse);

            var contact = new Contact();
            _mapperMock.Setup(x => x.Map<Contact>(contactFormDto)).Returns(contact);

            var contactRepoMock = new Mock<IRepository<Contact, Guid>>();
            _unitOfWorkMock.Setup(x => x.GetRepository<Contact, Guid>()).Returns(contactRepoMock.Object);

            contactRepoMock.Setup(x => x.AddAsync(contact)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(x => x.BeginTransactionAsync(cancellationToken)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(x => x.CommitTransactionAsync(cancellationToken)).Returns(Task.CompletedTask);

            _emailTemplateServiceMock
                .Setup(x => x.GetContactFormTemplate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync("EmailTemplate");

            _emailServiceMock.Setup(x =>
                x.SendEmailAsync(
                    _emailSettings.CustomerSupportEmail,
                    "New Contact Form Submission",
                    "EmailTemplate",
                    true,
                    null
                )
            ).Returns(Task.CompletedTask);

            var result = await _service.SendContactFormAsync(contactFormDto, cancellationToken);

            Assert.True(result.IsSuccess);
            Assert.Equal("Contact form submitted successfully.", result.Message);
            _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(cancellationToken), Times.Once);
            _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(cancellationToken), Times.Once);
            contactRepoMock.Verify(x => x.AddAsync(contact), Times.Once);
            _emailServiceMock.Verify(x =>
                x.SendEmailAsync(
                    _emailSettings.CustomerSupportEmail,
                    "New Contact Form Submission",
                    "EmailTemplate",
                    true,
                    null
                ),
                Times.Once
            );
        }

        [Fact]
        public async Task SendContactFormAsync_UserNotAuthenticated_ThrowsUnauthorizedException()
        {
            var contactFormDto = new ContactFormDto("Subject", "Message");
            var cancellationToken = CancellationToken.None;
            _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

            var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.SendContactFormAsync(contactFormDto, cancellationToken));
            Assert.Equal("User is not authenticated", ex.Message);
        }

        [Fact]
        public async Task SendContactFormAsync_UserNotFound_ThrowsNotFoundException()
        {
            var contactFormDto = new ContactFormDto("Subject", "Message");
            var cancellationToken = CancellationToken.None;
            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);

            _userServiceMock.Setup(x => x.GetUserByIdAsync(_userId, cancellationToken))
                .ReturnsAsync((ApiResponse<UserDto>)null!);

            var ex = await Assert.ThrowsAsync<NotFoundException>(() =>
                _service.SendContactFormAsync(contactFormDto, cancellationToken));
            Assert.Equal("User not found", ex.Message);
        }

        [Fact]
        public async Task SendContactFormAsync_WhenExceptionOccurs_RollsBackAndThrowsArgumentException()
        {
            var contactFormDto = new ContactFormDto("Subject", "Message");
            var cancellationToken = CancellationToken.None;
            _currentUserServiceMock.Setup(x => x.UserId).Returns(_userId);

            var userDto = new UserDto { UserName = "DuyHaoNguyen", Email = "duyhao301202@gmail.com" };
            var userApiResponse = ApiResponse<UserDto>.SuccessResponse(userDto);

            _userServiceMock.Setup(x => x.GetUserByIdAsync(_userId, cancellationToken))
                .ReturnsAsync(userApiResponse);

            _mapperMock.Setup(x => x.Map<Contact>(contactFormDto)).Throws(new InvalidOperationException("Mapping failed"));

            _unitOfWorkMock.Setup(x => x.BeginTransactionAsync(cancellationToken)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(x => x.RollbackTransactionAsync(cancellationToken)).Returns(Task.CompletedTask);

            var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.SendContactFormAsync(contactFormDto, cancellationToken));
            Assert.Contains("Mapping failed", ex.Message);
            _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(cancellationToken), Times.Once);
        }
    }
}