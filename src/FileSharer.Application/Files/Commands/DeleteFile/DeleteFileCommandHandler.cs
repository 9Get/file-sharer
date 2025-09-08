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
        var fileMetadata = await _context.Files.FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId);

        if (fileMetadata == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        await _fileStorageService.DeleteFileAsync(fileMetadata.StoredFileName, cancellationToken);

        _context.Files.Remove(fileMetadata);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("File deleted. FileId: {FileIf}, OwnerId: {OwnerId}", request.FileId, request.UserId);
    }
}