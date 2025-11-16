using ELearningAPI.Application.Contract.Cloudinary.Delete;
using ELearningAPI.Application.Contract.Cloudinary.Upload;
using Microsoft.AspNetCore.Http;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface ICloudinaryService
    {
        Task<RawUploadResult> SaveFileAsync(IFormFile file, string directoryPath, string fileName);
        Task<DeleteResult> DeleteFileAsync(string filePath, string resourceType);
        string GetFileUrl(string resourceType, string fileName);
    }
}