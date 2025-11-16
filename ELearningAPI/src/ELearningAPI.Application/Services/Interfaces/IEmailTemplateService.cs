using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IEmailTemplateService
    {
        Task<string> GetConfirmationEmailTemplate(string callbackUrl);
        Task<string> GetPasswordResetTemplate(string callbackUrl);
        Task<string> GetContactFormTemplate(string username, string email, string subject, string message);
    }
}
