using System.IO;
using System.Threading.Tasks;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Services;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Moq;
using Xunit;
namespace ELearningAPI.UnitTest.ELearningAPI.Infrastructure.Services.Tests;

public class EmailService_UnitTests
{
  private readonly Mock<IOptions<EmailSettings>> _emailSettingsMock = new();
  private readonly Mock<ILogger<EmailService>> _loggerMock = new();
  private readonly EmailSettings _emailSettings = new()
  {
    From = "test@domain.com",
    SmtpServer = "smtp.domain.com",
    Port = 587,
    UserName = "user",
    Password = "pass"
  };

  public EmailService_UnitTests()
  {
    _emailSettingsMock.Setup(x => x.Value).Returns(_emailSettings);
  }

  [Fact]
  public async Task SendEmailAsync_SendsEmailWithoutAttachment_ThrowsException()
  {
    var service = new EmailService(_emailSettingsMock.Object, _loggerMock.Object);

    // Expect any exception due to invalid SMTP credentials
    await Assert.ThrowsAnyAsync<Exception>(() =>
        service.SendEmailAsync("to@domain.com", "subject", "body", false, null)
    );
  }
  [Fact]
  public async Task SendEmailAsync_SendsEmailWithAttachment_ThrowsException()
  {
    var service = new EmailService(_emailSettingsMock.Object, _loggerMock.Object);

    var fileMock = new Mock<IFormFile>();
    var content = "Hello World from a Fake File";
    var fileName = "test.txt";
    var ms = new MemoryStream();
    var writer = new StreamWriter(ms);
    writer.Write(content);
    writer.Flush();
    ms.Position = 0;
    fileMock.Setup(_ => _.OpenReadStream()).Returns(ms);
    fileMock.Setup(_ => _.FileName).Returns(fileName);
    fileMock.Setup(_ => _.Length).Returns(ms.Length);
    fileMock.Setup(_ => _.CopyToAsync(It.IsAny<Stream>(), default)).Returns<Stream, System.Threading.CancellationToken>((stream, token) =>
    {
      ms.Position = 0;
      return ms.CopyToAsync(stream, token);
    });
    fileMock.Setup(_ => _.ContentType).Returns("text/plain");

    // Expect any exception due to invalid SMTP credentials
    await Assert.ThrowsAnyAsync<Exception>(() =>
        service.SendEmailAsync("to@domain.com", "subject", "body", false, fileMock.Object)
    );
  }

  [Fact]
  public async Task SendEmailAsync_LogsErrorOnSmtpFailure()
  {
    var service = new EmailService(_emailSettingsMock.Object, _loggerMock.Object);

    // Use invalid SMTP settings to force an exception
    _emailSettings.SmtpServer = "invalid";
    await Assert.ThrowsAnyAsync<Exception>(() =>
        service.SendEmailAsync("to@domain.com", "subject", "body", false, null)
    );
    _loggerMock.Verify(
        x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
        Times.AtLeastOnce
    );
  }
  [Fact]
  public async Task SendEmailAsync_AttachmentCopyThrows_LogsErrorAndThrows()
  {
    var service = new EmailService(_emailSettingsMock.Object, _loggerMock.Object);

    var fileMock = new Mock<IFormFile>();
    fileMock.Setup(f => f.FileName).Returns("fail.txt");
    fileMock.Setup(f => f.ContentType).Returns("text/plain");
    fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), default))
        .ThrowsAsync(new IOException("Simulated copy failure"));

    // Expect the exception to be thrown
    var ex = await Assert.ThrowsAsync<IOException>(() =>
        service.SendEmailAsync("to@domain.com", "subject", "body", false, fileMock.Object)
    );

    // Verify logger was called with the error
    _loggerMock.Verify(
        x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to add attachment")),
            It.IsAny<IOException>(),
            (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
        Times.Once
    );
  }
 
}