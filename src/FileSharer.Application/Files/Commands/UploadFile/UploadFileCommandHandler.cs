using FileSharer.Application.Common.Interfaces;
using FileSharer.Domain.Entities;
using MediatR;

namespace FileSharer.Application.Files.Commands.UploadFile;

public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public UploadFileCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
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

        return fileMetadata.Id;
    }
}