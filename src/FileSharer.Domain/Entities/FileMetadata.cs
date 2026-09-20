using System.ComponentModel.DataAnnotations;

namespace FileSharer.Domain.Entities;

public class FileMetadata
{
    public Guid Id { get; set; }

    [Required]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    public string StoredFileName { get; set; } = string.Empty;

    [Required]
    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime UploadDate { get; set; }

    public string OwnerId { get; set; } = string.Empty;
    public User? Owner { get; set; }

    public bool IsPublic { get; set; } = false;
    public Guid? PublicShareToken { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; } = null;
}