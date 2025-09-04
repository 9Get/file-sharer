namespace FileSharer.Application.Files.Queries;

public class FileDownloadDto
{
    public Stream FileStream { get; set; } = Stream.Null;
    public string ContentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;    
}