namespace ELearningAPI.Application.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Access denied", string code = "UNAUTHORIZED")
            : base(message, code, 401) { }
    }
}