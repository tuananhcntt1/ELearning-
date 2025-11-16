using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ELearningAPI.Application.Contract.Cloudinary.Delete;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ELearningAPI.Infrastructure.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task<Application.Contract.Cloudinary.Upload.RawUploadResult> SaveFileAsync(IFormFile file, string directoryPath, string fileName)
        {
            if (file == null || file.Length == 0)
                throw new CloudinaryException("File is empty or null.");

            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(fileName, stream),
                Folder = directoryPath,
                Overwrite = true,
                UseFilename = true,
                UniqueFilename = true
            };
            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.StatusCode != System.Net.HttpStatusCode.OK)
                throw new CloudinaryException($"Cloudinary upload failed: {result.Error?.Message}");

            if (result.SecureUrl == null || string.IsNullOrEmpty(result.PublicId))
                throw new CloudinaryException("Cloudinary upload did not return a file URL. The file may not have been uploaded. Check file type, size, and account limits.");

            return new Application.Contract.Cloudinary.Upload.RawUploadResult
            {
                StatusCode = result.StatusCode,
                Message = result.Error?.Message ?? "File uploaded successfully.",
                ResourceType = result.ResourceType.ToString(),
                AssetFolder = result.AssetFolder,
                DisplayName = result.DisplayName,
                SecureUrl = result.SecureUrl,
                PublicId = result.PublicId
            };
        }

        public async Task<DeleteResult> DeleteFileAsync(string filePath, string resourceType)
        {
            var resourceTypeEnum = Enum.TryParse(resourceType, true, out ResourceType resourceTypeValue)
                ? resourceTypeValue
                : throw new CloudinaryException($"Invalid resource type: {resourceType}");
            var delParams = new DeletionParams(filePath) { ResourceType = resourceTypeEnum };
            var result = await _cloudinary.DestroyAsync(delParams);
            if (result.Result != "ok")
                throw new CloudinaryException($"Cloudinary delete failed: {result.Error?.Message}");

            return new DeleteResult
            {
                Result = result.Result,
                Message = result.Error?.Message ?? "File deleted successfully."
            };
        }

        public string GetFileUrl(string resourceType, string fileUrl)
        {
            try
            {
                return _cloudinary.Api.UrlImgUp
                    .ResourceType(resourceType)
                    .Secure(true)
                    .BuildUrl(fileUrl.Replace("\\", "/"));
            }
            catch (Exception ex)
            {
                throw new CloudinaryException("An error occurred while generating Cloudinary file URL.", ex);
            }
        }
    }
}