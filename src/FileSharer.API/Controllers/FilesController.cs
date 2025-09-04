using FileSharer.Application.Common.Interfaces;
using FileSharer.Domain.Entities;
using FileSharer.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FileSharer.API.Controllers;

[ApiController]
[Route("api/files")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public FilesController(IFileStorageService fileStorageService, ApplicationDbContext context, UserManager<User> userManager)
    {
        _fileStorageService = fileStorageService;
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserFiles()
    {
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null)
        {
            return Unauthorized();
        }

        var files = await _context.Files
            .Where(f => f.OwnerId == user.Id)
            .Select(f => new
            {
                Id = f.Id,
                OriginalFileName = f.OriginalFileName,
                ContentType = f.ContentType,
                FilSize = f.FileSize,
                UploadDate = f.UploadDate
            })
            .OrderByDescending(f => f.UploadDate)
            .ToListAsync();

        return Ok(files);
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadFile(Guid id)
    {
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null)
        {
            return Unauthorized();
        }

        var fileMetadata = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == id && f.OwnerId == user.Id);

        if (fileMetadata == null)
        {
            return NotFound("File not found or you don't have permission to access it.");

        }

        var fileStream = await _fileStorageService.DownloadFileAsync(fileMetadata.StoredFileName);

        return new FileStreamResult(fileStream, fileMetadata.ContentType)
        {
            FileDownloadName = fileMetadata.OriginalFileName
        };
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is not selected or empty.");
        }

        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null)
        {
            return Unauthorized();
        }

        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        await using (var stream = file.OpenReadStream())
        {
            await _fileStorageService.UploadFileAsync(stream, storedFileName, file.ContentType);
        }

        var fileMetadata = new FileMetadata
        {
            Id = Guid.NewGuid(),
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadDate = DateTime.UtcNow,
            OwnerId = user.Id
        };

        _context.Files.Add(fileMetadata);
        await _context.SaveChangesAsync();

        return Ok(new { fileId = fileMetadata.Id, fileName = fileMetadata.OriginalFileName });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFile(Guid id)
    {
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null)
        {
            return Unauthorized();
        }

        var fileMetadata = await _context.Files
            .FirstOrDefaultAsync(f => f.Id == id && f.OwnerId == user.Id);

        if (fileMetadata == null)
        {
            return NotFound("File not found or you don't have permission to access it.");
        }

        await _fileStorageService.DeleteFileAsync(fileMetadata.StoredFileName);

        _context.Files.Remove(fileMetadata);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}