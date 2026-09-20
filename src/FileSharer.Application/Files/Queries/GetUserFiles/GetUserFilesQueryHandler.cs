using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Queries.GetUserFiles;

public class GetUserFilesQueryHandler : IRequestHandler<GetUserFilesQuery, List<FileDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUserFilesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<FileDto>> Handle(GetUserFilesQuery request, CancellationToken cancellationToken)
    {
        var files = await _context.Files
            .Where(f => f.OwnerId == request.UserId && f.IsDeleted == false)
            .Select(f => new FileDto
            {
                Id = f.Id,
                OriginalFileName = f.OriginalFileName,
                ContentType = f.ContentType,
                FileSize = f.FileSize,
                UploadDate = f.UploadDate,
                IsPublic = f.IsPublic
            })
            .OrderByDescending(f => f.UploadDate)
            .ToListAsync(cancellationToken);

        return files;
    }
}