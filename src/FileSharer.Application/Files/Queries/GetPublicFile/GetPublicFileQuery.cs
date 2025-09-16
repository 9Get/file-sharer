using MediatR;

namespace FileSharer.Application.Files.Queries.GetPublicFile;

public record GetPublicFileQuery(Guid ShareToken) : IRequest<FileDownloadDto>;