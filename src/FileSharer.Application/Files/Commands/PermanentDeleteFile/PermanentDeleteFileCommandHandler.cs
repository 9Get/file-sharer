using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Commands.PermanentDeleteFile;

public class PermanentDeleteFileCommandHandler : IRequestHandler<PermanentDeleteFileCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public PermanentDeleteFileCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task Handle(PermanentDeleteFileCommand request, CancellationToken cancellationToken)
    {
        var file = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId, cancellationToken);

        if (file == null) throw new NotFoundException("File", request.FileId);

        await _fileStorageService.DeleteFileAsync(file.StoredFileName, cancellationToken);

        _context.Files.Remove(file);
        await _context.SaveChangesAsync(cancellationToken);
    }
}