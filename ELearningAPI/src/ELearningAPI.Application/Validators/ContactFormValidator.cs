using ELearningAPI.Application.DTOs.User;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class ContactFormValidator : AbstractValidator<ContactFormDto>
    {
        public ContactFormValidator()
        {
            RuleFor(c => c.Subject)
                .NotEmpty()
                .WithMessage("Subject is required.");
            RuleFor(c => c.Message)
                .NotEmpty()
                .WithMessage("Message is required.");
        }
    }
}
