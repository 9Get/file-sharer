using FileSharer.Application.Common.Interfaces;
using FileSharer.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FileSharer.Application.Files.Commands.UploadFile;

public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<UploadFileCommandHandler> _logger;

    public UploadFileCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService, ILogger<UploadFileCommandHandler> logger)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task<Guid> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(request.FileName)}";

        await _fileStorageService.UploadFileAsync(request.FileStream, storedFileName, request.ContentType, cancellationToken);

        var fileMetadata = new FileMetadata
        {
            Id = Guid.NewGuid(),
            OriginalFileName = request.FileName,
            StoredFileName = storedFileName,
            ContentType = request.ContentType,
            FileSize = request.FileSize,
            UploadDate = DateTime.UtcNow,
            OwnerId = request.OwnerId
        };

        _context.Files.Add(fileMetadata);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("File uploaded successfully. Filename: {FileName}, FileId: {FileId}, OwnerId: {OwnerId}",
            fileMetadata.OriginalFileName, fileMetadata.Id, fileMetadata.OwnerId);

        return fileMetadata.Id;
    }
}