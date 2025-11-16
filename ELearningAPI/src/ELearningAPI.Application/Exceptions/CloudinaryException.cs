using System.Net;

namespace ELearningAPI.Application.Exceptions
{
    public class CloudinaryException : BaseException
    {
        public CloudinaryException(string message)
            : base(message, "CLOUDINARY_ERROR", (int)HttpStatusCode.BadGateway) { }

        public CloudinaryException(string message, Exception innerException)
            : base(message, "CLOUDINARY_ERROR", (int)HttpStatusCode.BadGateway, innerException) { }
    }
}