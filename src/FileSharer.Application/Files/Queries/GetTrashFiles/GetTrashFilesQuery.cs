using MediatR;
namespace FileSharer.Application.Files.Queries.GetTrashFiles;

public record GetTrashFilesQuery(string UserId) : IRequest<List<FileDto>>;