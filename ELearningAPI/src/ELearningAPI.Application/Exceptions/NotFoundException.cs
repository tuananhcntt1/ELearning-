namespace ELearningAPI.Application.Exceptions
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message, string code = "NOT_FOUND")
            : base(message, code, 404) { }

        public NotFoundException(string entityName, object key, string code = "NOT_FOUND")
            : base($"{entityName} with key '{key}' was not found", code, 404) { }
    }
}