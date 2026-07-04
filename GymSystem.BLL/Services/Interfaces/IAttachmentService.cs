
namespace GymSystem.BLL.Services.Interfaces
{
    public interface IAttachmentService
    {
        // file stream
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);

        bool Delete(string fileName , string folderName);

        (Stream stream , string contentType)? GetFile(string fileName , string folderName);
    }
}
