using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Commands.RestoreFile;

public class RestoreFileCommandHandler : IRequestHandler<RestoreFileCommand>
{
    private readonly IApplicationDbContext _context;

    public RestoreFileCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task Handle(RestoreFileCommand request, CancellationToken cancellationToken)
    {
        var file = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId, cancellationToken);

        if (file == null) throw new NotFoundException("File", request.FileId);

        file.IsDeleted = false;
        file.DeletedAt = null;
        
        await _context.SaveChangesAsync(cancellationToken);
    }
}