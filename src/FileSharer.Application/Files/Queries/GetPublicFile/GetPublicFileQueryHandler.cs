using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Queries.GetPublicFile;

public class GetPublicFileQueryHandler : IRequestHandler<GetPublicFileQuery, FileDownloadDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public GetPublicFileQueryHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<FileDownloadDto> Handle(GetPublicFileQuery request, CancellationToken cancellationToken)
    {
        var fileMetadata = await _context.Files
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.PublicShareToken == request.ShareToken && f.IsPublic, cancellationToken);

        if (fileMetadata == null)
        {
            throw new NotFoundException("Shared file not found or link has been revorked.");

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