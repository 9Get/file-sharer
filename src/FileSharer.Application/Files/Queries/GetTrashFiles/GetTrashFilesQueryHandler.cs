using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Queries.GetTrashFiles;

public class GetTrashFilesQueryHandler : IRequestHandler<GetTrashFilesQuery, List<FileDto>>
{
    private readonly IApplicationDbContext _context;
    public GetTrashFilesQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<FileDto>> Handle(GetTrashFilesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Files
            .Where(f => f.OwnerId == request.UserId && f.IsDeleted == true)
            .Select(f => new FileDto
            {
                Id = f.Id,
                OriginalFileName = f.OriginalFileName,
                ContentType = f.ContentType,
                FileSize = f.FileSize,
                UploadDate = f.UploadDate
            })
            .ToListAsync(cancellationToken);
    }
}