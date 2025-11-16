namespace ELearningAPI.Application.Contract.Cloudinary.Upload
{
    public class RawUploadResult : UploadResult
    {
        //
        // Summary:
        //     Gets or sets type of the uploaded asset.
        public string ResourceType { get; set; } = string.Empty;
    }
}
