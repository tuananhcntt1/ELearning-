using System;
using System.Collections.Generic;
using System.Linq;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Domain.Enums;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public class UserValidator
    { 
        public class CreateUserValidator : AbstractValidator<CreateUserDto>
        {
            public CreateUserValidator()
            {
                RuleFor(x => x.Username)
                    .NotEmpty().WithMessage("Username is required.")
                    .MinimumLength(3).WithMessage("Username must be at least 3 characters long.");

                RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("Email is required.")
                    .EmailAddress().WithMessage("Email must be a valid email address.");

                RuleFor(x => x.Password)
                    .NotEmpty().WithMessage("Password is required.")
                    .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
                    .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                    .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

                RuleFor(x => x.FullName)
                    .NotEmpty().WithMessage("Full name is required.")
                    .MaximumLength(200).WithMessage("Full name must not exceed 200 characters.");

                RuleFor(x => x.DateOfBirth)
                    .NotEmpty().WithMessage("Date of birth is required.")
                    .Must(x => x.IsValidAge())
                    .WithMessage(DateTimeHelper.GetAgeValidationMessage());

                RuleFor(x => x.Address)
                    .NotEmpty().WithMessage("Address is required.")
                    .MaximumLength(300).WithMessage("Address must not exceed 300 characters.");


                RuleFor(x => x.Roles)
                    .NotNull().WithMessage("Roles must be provided.")
                    .Must(r => r.Count > 0).WithMessage("At least one role is required.");

                When(x => x.Roles != null
                    && x.Roles.Any(r => !string.IsNullOrWhiteSpace(r)), () =>
                {
                    RuleFor(x => x.Roles)
                    .Must(NoDuplicates)
                    .WithMessage("Duplicate roles are not allowed.");

                    RuleForEach(x => x.Roles)
                    .Cascade(CascadeMode.Stop)
                    .Must(BeValidEnumValue)
                    .WithMessage(role => $"'{role}' is not a valid {nameof(UserRole)}.");
                });
            }

        }

        public class UpdateUserValidator : AbstractValidator<UpdateProfileDto>
        {
            public UpdateUserValidator()
            {
                RuleFor(x => x.FullName)
                    .MaximumLength(200)
                    .WithMessage("Full name must not exceed 200 characters.");

                RuleFor(x => x.Address)
                    .MaximumLength(300)
                    .WithMessage("Address must not exceed 300 characters.");

                RuleFor(x => x.DateOfBirth)
                    .Must(d => d == null || d.IsValidAge())
                    .WithMessage(DateTimeHelper.GetAgeValidationMessage());
            }
        }

        public class UpdateUserForAdminValidator : AbstractValidator<UpdateUserForAdminDto>
        {
            public UpdateUserForAdminValidator()
            {
                RuleFor(x => x.FullName)
                    .MaximumLength(200)
                    .WithMessage("Full name must not exceed 200 characters.");

                RuleFor(x => x.Address)
                    .MaximumLength(300)
                    .WithMessage("Address must not exceed 300 characters.");

                RuleFor(x => x.DateOfBirth)
                .Must(d => d == null || d.IsValidAge())
                    .WithMessage(DateTimeHelper.GetAgeValidationMessage());
                When(x => x.Roles != null
                && x.Roles.Any(r => !string.IsNullOrWhiteSpace(r)), () =>
                {
                    RuleFor(x => x.Roles)
                        .Must(NoDuplicates)
                        .WithMessage("Duplicate roles are not allowed.");

                    RuleForEach(x => x.Roles)
                        .Cascade(CascadeMode.Stop)
                        .Must(BeValidEnumValue)
                        .WithMessage(role => $"'{role}' is not a valid {nameof(UserRole)}.");
                });
        }


        }
        private static bool NoDuplicates(IList<string> roles) =>
        roles.Distinct(StringComparer.OrdinalIgnoreCase).Count() == roles.Count;
        private static bool BeValidEnumValue(string role) =>
            Enum.TryParse(typeof(UserRole), role, ignoreCase: true, out var parsed)
            && Enum.IsDefined(typeof(UserRole), parsed);
    }
}