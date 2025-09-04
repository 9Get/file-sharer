using MediatR;

namespace FileSharer.Application.Files.Commands.UploadFile;

public class UploadFileCommand : IRequest<Guid>
{
    public Stream FileStream { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string OwnerId { get; set; } = string.Empty;    
}