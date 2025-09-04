using FileSharer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<FileMetadata> Files { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}