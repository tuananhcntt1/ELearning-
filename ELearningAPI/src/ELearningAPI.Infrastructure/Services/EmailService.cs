using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ELearningAPI.Infrastructure.Services
{
    public class EmailService(
        IOptions<EmailSettings> emailSettings,
        ILogger<EmailService> logger) : IEmailService
    {
        private readonly EmailSettings _emailConfig = emailSettings.Value;

        public async Task SendEmailAsync(
            string receiver,
            string subject,
            string body,
            bool isHtml = true,
            IFormFile? attachment = null)
        {
            var email = CreateEmailMessage(receiver, subject, body, isHtml);

            if (attachment != null)
            {
                await AddAttachment(email, attachment);
            }

            await SendEmail(email);
        }

        private MimeMessage CreateEmailMessage(string receiver, string subject, string body, bool isHtml)
        {
            var email = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_emailConfig.From),
                Subject = subject
            };

            email.To.Add(MailboxAddress.Parse(receiver));

            var builder = new BodyBuilder();
            if (isHtml) builder.HtmlBody = body;
            else builder.TextBody = body;

            email.Body = builder.ToMessageBody();

            return email;
        }

        private async Task AddAttachment(MimeMessage email, IFormFile attachment)
        {
            try
            {
                using var ms = new MemoryStream();
                await attachment.CopyToAsync(ms);
                ms.Position = 0;

                var builder = new BodyBuilder();
                builder.Attachments.Add(
                    attachment.FileName,
                    ms.ToArray(),
                    ContentType.Parse(attachment.ContentType)
                );

                email.Body = builder.ToMessageBody();

                logger.LogInformation(
                    "Added attachment: {FileName}, Size: {Size} bytes",
                    attachment.FileName,
                    attachment.Length
                );
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to add attachment {FileName}", attachment.FileName);
                throw;
            }
        }

        private async Task SendEmail(MimeMessage email)
        {
            try
            {
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(
                    _emailConfig.SmtpServer,
                    _emailConfig.Port,
                    SecureSocketOptions.StartTls    
                );
                await smtp.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send email to {Receiver}", email.To);
                throw;
            }
        }
    }
}