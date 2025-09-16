using System.Net.Mime;
using FileSharer.Application.Files.Queries.GetPublicFile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FileSharer.API.Controllers;

[ApiController]
[Route("api/public/files")]
[AllowAnonymous]
public class PublicFilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PublicFilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{token}")]
    public async Task<IActionResult> DownloadPublicFile(Guid token)
    {
        var query = new GetPublicFileQuery(token);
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
}