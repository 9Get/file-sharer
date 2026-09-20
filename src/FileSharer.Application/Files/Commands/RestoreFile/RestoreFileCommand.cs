using MediatR;
namespace FileSharer.Application.Files.Commands.RestoreFile;

public record RestoreFileCommand(Guid FileId, string UserId) : IRequest;