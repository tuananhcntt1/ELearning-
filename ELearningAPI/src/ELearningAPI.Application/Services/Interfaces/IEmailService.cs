using Microsoft.AspNetCore.Http;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string receiver, string subject, string body, bool isHtml = true, IFormFile? attachment = null);
    }
}