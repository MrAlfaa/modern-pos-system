using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using ModernPosSystem.Configurations;
using ModernPosSystem.Helpers;

namespace ModernPosSystem.Services;

public class CloudinaryImageStorageService(
    IOptions<CloudinaryOptions> options,
    ILogger<CloudinaryImageStorageService> logger) : IImageStorageService
{
    private readonly CloudinaryOptions _options = options.Value;

    public async Task<ServiceResult<string>> UploadProductImageAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            return ServiceResult<string>.Failure("Select a valid image file.");
        }

        if (string.IsNullOrWhiteSpace(_options.CloudName) ||
            string.IsNullOrWhiteSpace(_options.ApiKey) ||
            string.IsNullOrWhiteSpace(_options.ApiSecret))
        {
            return ServiceResult<string>.Failure("Cloudinary is not configured. Add Cloudinary secrets before uploading product images.");
        }

        if (!string.IsNullOrWhiteSpace(file.ContentType) && !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<string>.Failure("Only image uploads are supported.");
        }

        var account = new Account(_options.CloudName, _options.ApiKey, _options.ApiSecret);
        var cloudinary = new Cloudinary(account);

        try
        {
            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = _options.Folder,
                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var response = await cloudinary.UploadAsync(uploadParams, cancellationToken);
            if (response.Error is not null)
            {
                logger.LogWarning("Cloudinary upload failed: {Message}", response.Error.Message);
                return ServiceResult<string>.Failure("Product image upload failed. Please try again.");
            }

            return string.IsNullOrWhiteSpace(response.SecureUrl?.AbsoluteUri)
                ? ServiceResult<string>.Failure("Cloudinary did not return an image URL.")
                : ServiceResult<string>.Success(response.SecureUrl.AbsoluteUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Product image upload to Cloudinary failed.");
            return ServiceResult<string>.Failure("Unable to upload the image right now.");
        }
    }
}
