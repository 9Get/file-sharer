using FileSharer.Application.Common.Interfaces;
using FileSharer.Application.Files.Commands.DeleteFile;
using FileSharer.Application.Files.Commands.UploadFile;
using FileSharer.Application.Files.Queries.DownloadFile;
using FileSharer.Application.Files.Queries.GetUserFiles;
using FileSharer.Domain.Entities;
using FileSharer.Infrastructure.Persistence;
using MediatR;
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
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null)
        {
            return Unauthorized();
        }

        try
        {
            var query = new DownloadFileQuery { FileId = id, UserId = user.Id };
            var result = await _mediator.Send(query);

            return new FileStreamResult(result.FileStream, result.ContentType)
            {
                FileDownloadName = result.FileName
            };
        }
        catch (Exception ex) {
            return NotFound(ex.Message);
        }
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

        try
        {
            var command = new DeleteFileCommand { FileId = id, UserId = user.Id };
            await _mediator.Send(command);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    private async Task<User?> GetCurrentUserAsync() {
        return await _userManager.FindByNameAsync(User.Identity!.Name!);
    }
}