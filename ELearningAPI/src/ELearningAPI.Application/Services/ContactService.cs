using AutoMapper;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ELearningAPI.Application.Services
{
    public class ContactService(
        ILogger<ContactService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        IUserService userService,
        IEmailService emailService,
        IEmailTemplateService emailTemplateService,
        IOptions<EmailSettings> emailSettings) : IContactService
    {
        public async Task<ApiResponse> SendContactFormAsync(ContactFormDto contactFormDto, CancellationToken cancellationToken)
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var currentUserId =
                    currentUserService.UserId
                    ?? throw new UnauthorizedException("User is not authenticated");
                var currentUser = await userService.GetUserByIdAsync(currentUserId, cancellationToken)
                    ?? throw new NotFoundException("User not found");

                var contact = mapper.Map<Contact>(contactFormDto);
                contact.UserId = currentUserId;
                contact.Name = currentUser.Data!.UserName!;
                contact.Email = currentUser.Data!.Email!;

                await unitOfWork.GetRepository<Contact, Guid>().AddAsync(contact);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                logger.LogInformation("Contact form submitted by user {UserId}: {@ContactForm}", currentUserId, contactFormDto);

                var template = await emailTemplateService.GetContactFormTemplate(
                    currentUser.Data.UserName!,
                    currentUser.Data.Email!,
                    contactFormDto.Subject,
                    contactFormDto.Message
                );

                await emailService.SendEmailAsync(
                    emailSettings.Value.CustomerSupportEmail,
                    "New Contact Form Submission",
                    template
                );

                return ApiResponse.SuccessResponse("Contact form submitted successfully.");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                if (ex is NotFoundException || ex is UnauthorizedException)
                    throw;
                throw new ArgumentException(ex.Message, ex);
            }
        }
    }
}