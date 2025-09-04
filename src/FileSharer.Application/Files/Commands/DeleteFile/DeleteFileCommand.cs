using MediatR;

namespace FileSharer.Application.Files.Commands.DeleteFile;

public class DeleteFileCommand : IRequest
{
    public Guid FileId { get; set; }
    public string UserId { get; set; } = string.Empty;
}