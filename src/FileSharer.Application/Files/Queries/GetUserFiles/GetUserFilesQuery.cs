using MediatR;

namespace FileSharer.Application.Files.Queries.GetUserFiles;

public class GetUserFilesQuery : IRequest<List<FileDto>>
{
    public string UserId { get; set; } = string.Empty;
}