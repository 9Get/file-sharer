using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Commands.DeleteFile;

public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DeleteFileCommandHandler(IApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        var fileMetadata = await _context.Files.FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.UserId);

        if (fileMetadata == null)
        {
            throw new Exception("File not fount or user does not have permission.");
        }

        await _fileStorageService.DeleteFileAsync(fileMetadata.StoredFileName, cancellationToken);

        _context.Files.Remove(fileMetadata);

        await _context.SaveChangesAsync(cancellationToken);
    }
}