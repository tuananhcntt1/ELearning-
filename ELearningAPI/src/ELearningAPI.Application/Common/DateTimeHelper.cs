using System;

namespace ELearningAPI.Application.Common
{
    public static class DateTimeHelper
    {
        private const int MinimumAge = 5;
        private const int MaximumAge = 120;

        public static bool IsValidAge(this DateTime? dateOfBirth)
        {
            if (!dateOfBirth.HasValue)
                return false;

            var today = DateTime.UtcNow.Date;
            var age = today.Year - dateOfBirth.Value.Year;

            if (dateOfBirth.Value.Date > today.AddYears(-age))
            {
                age--;
            }

            return age >= MinimumAge && age <= MaximumAge;
        }

        public static string GetAgeValidationMessage()
        {
            return $"Age must be between {MinimumAge} and {MaximumAge} years old.";
        }
    }
}
