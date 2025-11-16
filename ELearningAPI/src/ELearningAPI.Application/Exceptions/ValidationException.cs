using System.Text;

namespace ELearningAPI.Application.Exceptions
{
    public class ValidationException : BaseException
    {
        public Dictionary<string, string[]> Errors { get; }

        public ValidationException(string message, Dictionary<string, string[]> errors)
            : base(message, "VALIDATION_ERROR", 400)
        {
            Errors = errors ?? [];
        }

        public ValidationException(string message)
            : base(message, "VALIDATION_ERROR", 400)
        {
            Errors = [];
        }

        public ValidationException(Dictionary<string, string[]> errors)
            : base("One or more validation errors occurred.", "VALIDATION_ERROR", 400)
        {
            Errors = errors ?? [];
        }

        public string GetAllErrorMessages()
        {
            var errors = Errors.SelectMany(kvp => kvp.Value.Select(error => $"{kvp.Key}: {error}"));

            StringBuilder stringBuilder = new();
            foreach (var error in errors)
            {
                stringBuilder.AppendLine(error);
            }

            return stringBuilder.ToString().TrimEnd();
        }
    }
}