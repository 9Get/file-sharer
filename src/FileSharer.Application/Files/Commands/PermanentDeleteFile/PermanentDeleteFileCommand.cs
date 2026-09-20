using MediatR;
namespace FileSharer.Application.Files.Commands.PermanentDeleteFile;

public record PermanentDeleteFileCommand(Guid FileId, string UserId) : IRequest;