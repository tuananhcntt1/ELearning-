using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IContactService
    {
        Task<ApiResponse> SendContactFormAsync(ContactFormDto contactFormDto, CancellationToken cancellationToken);
    }
}
