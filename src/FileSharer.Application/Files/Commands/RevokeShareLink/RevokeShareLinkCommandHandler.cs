using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Commands.RevokeShareLink;

public class RevokeShareLinkCommandHandler : IRequestHandler<RevokeShareLinkCommand>
{
    private readonly IApplicationDbContext _context;

    public RevokeShareLinkCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(RevokeShareLinkCommand request, CancellationToken cancellationToken)
    {
        var file = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.OwnerId, cancellationToken);

        if (file == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        file.IsPublic = false;
        file.PublicShareToken = null;
        await _context.SaveChangesAsync(cancellationToken);
    }
}