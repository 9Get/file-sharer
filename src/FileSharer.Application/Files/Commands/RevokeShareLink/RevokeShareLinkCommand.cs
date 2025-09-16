using MediatR;

namespace FileSharer.Application.Files.Commands.RevokeShareLink;

public record RevokeShareLinkCommand(Guid FileId, string OwnerId) : IRequest;