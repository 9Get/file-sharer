using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FileSharer.Application.Files.Commands.DeleteFile;

public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<DeleteFileCommandHandler> _logger;

    public DeleteFileCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService, ILogger<DeleteFileCommandHandler> logger)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        var fileMetadata = await _context.Files.FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId, cancellationToken);

        if (fileMetadata == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        fileMetadata.IsDeleted = true;
        fileMetadata.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("File moved to trash. FileId: {FileId}, OwnerId: {OwnerId}", request.FileId, request.UserId);
    }
}