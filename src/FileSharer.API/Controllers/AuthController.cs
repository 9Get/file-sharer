using FileSharer.Application.Auth.Commands.RegisterUser;
using FileSharer.Application.Auth.Queries.LoginUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FileSharer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
    {
        await _mediator.Send(command);
        return Ok(new { Message = "User created successfully!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserQuery command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}