using System.Net;

namespace ELearningAPI.Application.Contract.Cloudinary
{
    public abstract class BaseResult
    {
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}