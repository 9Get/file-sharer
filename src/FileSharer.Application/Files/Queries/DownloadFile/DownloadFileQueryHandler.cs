using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Queries.DownloadFile;

public class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, FileDownloadDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DownloadFileQueryHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<FileDownloadDto> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        var fileMetadata = await _context.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId, cancellationToken);

        if (fileMetadata == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        var fileStream = await _fileStorageService.DownloadFileAsync(fileMetadata.StoredFileName, cancellationToken);

        return new FileDownloadDto
        {
            FileStream = fileStream,
            ContentType = fileMetadata.ContentType,
            FileName = fileMetadata.OriginalFileName
        };
    }
}