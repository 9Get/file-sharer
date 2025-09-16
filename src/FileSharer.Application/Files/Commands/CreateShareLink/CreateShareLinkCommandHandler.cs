using FileSharer.Application.Common.Exceptions;
using FileSharer.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.Application.Files.Commands.CreateShareLink;

public class CreateShareLinkCommandHandler : IRequestHandler<CreateShareLinkCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CreateShareLinkCommandHandler(IApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<string> Handle(CreateShareLinkCommand request, CancellationToken cancellationToken)
    {
        var file = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == request.FileId && f.OwnerId == request.OwnerId, cancellationToken);

        if (file == null)
        {
            throw new NotFoundException("File", request.FileId);
        }

        if (file.IsPublic && file.PublicShareToken.HasValue)
        {
            return BuildPublicUrl(file.PublicShareToken.Value);
        }

        file.IsPublic = true;
        file.PublicShareToken = Guid.NewGuid();

        await _context.SaveChangesAsync(cancellationToken);
        return BuildPublicUrl(file.PublicShareToken.Value);
    }

    private string BuildPublicUrl(Guid token)
    {
        var request = _httpContextAccessor.HttpContext!.Request;
        var baseUrl = $"{request.Scheme}://{request.Host}";
        return $"{baseUrl}/api/public/files/{token}";
    }
}