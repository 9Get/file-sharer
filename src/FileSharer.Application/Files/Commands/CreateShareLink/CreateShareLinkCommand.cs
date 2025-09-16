using MediatR;

namespace FileSharer.Application.Files.Commands.CreateShareLink;

public record CreateShareLinkCommand(Guid FileId, string OwnerId) : IRequest<string>;