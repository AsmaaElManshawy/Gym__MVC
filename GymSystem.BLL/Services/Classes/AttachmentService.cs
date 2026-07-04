

using GymSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymSystem.BLL.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly long _MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] _AllowedExtensions = { ".png", ".jpeg", ".jpg" };

        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public bool Delete(string fileName, string folderName)
        {

            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, folderName, fileName);

                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed To Delete File !");
                return false;
            }

        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;

            var fullPath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(fullPath)) return null;

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            var Extension = Path.GetExtension(fullPath).ToLower();
            var contentType = Extension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream" //Binary Data
            };

            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {

            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            // file size
            if (fileStream.Length > _MaxFileSize)
            {
                _logger.LogError($"File Rejected : Too Large {fileStream.Length} Bytes");
                return null;
            }
            // Extension
            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(Extension) || !_AllowedExtensions.Contains(Extension))
            {
                _logger.LogError($"File Rejected : This Extension Not Allowed");
                return null;
            }

            // locat folder
            var uploadsFolder = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder);

            // if folder exist return it else create it
            var storedFileName = $"{Guid.NewGuid()}{fileName}";
            var FilePath = Path.Combine(uploadsFolder, storedFileName);

            try
            {
                // file stream
                using var fs = new FileStream(FilePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed To Upload Photo !");
                return null;
            }
        }
    }
}
