using System.Net.Mime;
using System.Security.Claims;
using FileSharer.Application.Files.Commands.CreateShareLink;
using FileSharer.Application.Files.Commands.DeleteFile;
using FileSharer.Application.Files.Commands.PermanentDeleteFile;
using FileSharer.Application.Files.Commands.RestoreFile;
using FileSharer.Application.Files.Commands.RevokeShareLink;
using FileSharer.Application.Files.Commands.UploadFile;
using FileSharer.Application.Files.Queries.DownloadFile;
using FileSharer.Application.Files.Queries.GetTrashFiles;
using FileSharer.Application.Files.Queries.GetUserFiles;
using FileSharer.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FileSharer.API.Controllers;

[ApiController]
[Route("api/files")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly UserManager<User> _userManager;

    public FilesController(IMediator mediator, UserManager<User> userManager)
    {
        _mediator = mediator;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserFiles()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var query = new GetUserFilesQuery { UserId = user.Id };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> DownloadFile(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var query = new DownloadFileQuery { FileId = id, UserId = user.Id };
        var result = await _mediator.Send(query);

        var isInlineContentType = result.ContentType.StartsWith("image/") ||
                                  result.ContentType.StartsWith("video/") ||
                                  result.ContentType.StartsWith("ausio/") ||
                                  result.ContentType == "application/pdf" ||
                                  result.ContentType.StartsWith("text/");

        if (isInlineContentType)
        {
            var contentDisposition = new ContentDisposition
            {
                FileName = result.FileName,
                Inline = true,
            };
            Response.Headers.Append("Content-Disposition", contentDisposition.ToString());

            return new FileStreamResult(result.FileStream, result.ContentType);
        }
        else
        {
            return new FileStreamResult(result.FileStream, result.ContentType)
            {
                FileDownloadName = result.FileName
            };
        }

    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is not selected or empty.");
        }

        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var command = new UploadFileCommand
        {
            FileStream = file.OpenReadStream(),
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            OwnerId = user.Id
        };

        var fileId = await _mediator.Send(command);

        return Ok(new { fileId = fileId, fileName = file.FileName });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFile(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var command = new DeleteFileCommand { FileId = id, UserId = user.Id };
        await _mediator.Send(command);

        return NoContent();
    }

    [HttpPost("{id}/share")]
    public async Task<IActionResult> CreateShareLink(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var command = new CreateShareLinkCommand(id, user.Id);
        var publicUrl = await _mediator.Send(command);

        return Ok(new { PublicUrl = publicUrl });
    }

    [HttpDelete("{id}/share")]
    public async Task<IActionResult> RevokeShareLink(Guid id)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return Unauthorized();
        }

        var command = new RevokeShareLinkCommand(id, user.Id);
        await _mediator.Send(command);

        return NoContent();
    }

    private async Task<User?> GetCurrentUserAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return null;
        }

        return await _userManager.FindByIdAsync(userId);
    }
    
    [HttpGet("trash")]
    public async Task<IActionResult> GetTrashFiles()
    {
        var user = await GetCurrentUserAsync();

        if (user == null) 
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new GetTrashFilesQuery(user.Id));

        return Ok(result);
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> RestoreFile(Guid id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null) 
        {
            return Unauthorized();
        }

        await _mediator.Send(new RestoreFileCommand(id, user.Id));

        return NoContent();
    }

    [HttpDelete("{id}/permanent")]
    public async Task<IActionResult> PermanentDelete(Guid id)
    {
        var user = await GetCurrentUserAsync();

        if (user == null) 
        {
            return Unauthorized();
        }

        await _mediator.Send(new PermanentDeleteFileCommand(id, user.Id));

        return NoContent();
    }
}