namespace ELearningAPI.Application.Contract.Cloudinary.Upload
{
    public abstract class UploadResult : BaseResult
    {
        //
        // Summary:
        //     Gets or sets the ID of uploaded asset.
        public string AssetId { get; set; } = string.Empty;

        //
        // Summary:
        //     Gets or sets public ID of uploaded asset.
        public string PublicId { get; set; } = string.Empty;

        //
        // Summary:
        //     Gets or sets the HTTPS URL for securely accessing the uploaded asset.
        public Uri? SecureUrl { get; set; }

        //
        // Summary:
        //     Gets or sets the folder where the asset is stored in the Media Library. This
        //     value does not impact the asset’s Public ID.
        public string AssetFolder { get; set; } = string.Empty;

        //
        // Summary:
        //     Gets or sets the name that is displayed for the asset in the Media Library. This
        //     value does not impact the asset’s Public ID.
        public string DisplayName { get; set; } = string.Empty;
    }
}
