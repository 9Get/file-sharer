namespace FileSharer.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task UploadFileAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> DownloadFileAsync(string fileName, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string fileName, CancellationToken cancellationToken = default);
}