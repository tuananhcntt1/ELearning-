namespace ELearningAPI.Application.Exceptions
{
    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "Access to this resource is forbidden.", string code = "FORBIDDEN")
            : base(message, code, 403) { }

        public ForbiddenException(string message, string code, Exception innerException)
            : base(message, code, 403, innerException) { }
    }
}