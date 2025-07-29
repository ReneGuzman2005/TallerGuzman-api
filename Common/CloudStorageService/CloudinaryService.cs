using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

public class CloudinaryService
{
	private readonly Cloudinary _cloudinary;

	public CloudinaryService(IConfiguration config)
	{
		var cloudName = Environment.GetEnvironmentVariable("CLOUDINARY_CLOUD_NAME");
		var apiKey = Environment.GetEnvironmentVariable("CLOUDINARY_API_KEY");
		var apiSecret = Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET");

		var account = new Account(cloudName, apiKey, apiSecret);

		_cloudinary = new Cloudinary(account);
	}

	public async Task<string> UploadFileAsync(IFormFile file, string folderName)
	{
		using var stream = file.OpenReadStream();

		var uploadParams = new RawUploadParams
		{
			File = new FileDescription(file.FileName, stream),
			Folder = folderName,
			PublicId = Path.GetFileNameWithoutExtension(file.FileName),
			Overwrite = true
		};

		var result = await _cloudinary.UploadAsync(uploadParams);
		return result.SecureUrl.ToString();
	}

	public async Task DeleteFileAsync(string publicId, string folderName)
	{
		var deletionParams = new DeletionParams($"{folderName}/{publicId}")
		{
			ResourceType = ResourceType.Raw
		};

		await _cloudinary.DestroyAsync(deletionParams);
	}
}
