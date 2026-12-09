using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {

        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger)
        {
            this._env = env;
            this._logger = logger;
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete attachment {File}.", fileName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("File size exceeds the maximum limit of {MaxFileSize} bytes.", MaxFileSize);
                return null;
            }
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if(string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("File extension {Extension} is not allowed.");
                return null;
            }

            var UploadsFolder = GetFolderPath(folderName);
            Directory.CreateDirectory(UploadsFolder);

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(UploadsFolder, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);

                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload file.");
                return null;
            }
        }


        private string GetFolderPath(string folderName) => Path.Combine(_env.WebRootPath, folderName);  

    } 
}
