using MediatR;

namespace FileSharer.Application.Files.Queries.DownloadFile;

public class DownloadFileQuery : IRequest<FileDownloadDto>
{
    public Guid FileId { get; set; }
    public string UserId { get; set; } = string.Empty;
}