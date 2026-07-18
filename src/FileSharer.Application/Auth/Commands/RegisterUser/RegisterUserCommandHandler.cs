using FileSharer.Application.Common.Exceptions;
using FileSharer.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace FileSharer.Application.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand>
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<RegisterUserCommandHandler> _logger;

    public RegisterUserCommandHandler(UserManager<User> userManager, ILogger<RegisterUserCommandHandler> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            _logger.LogWarning("Password reset requested for non-existent email: {Email}", request.Email);
            return;
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // Внимание: URL захардкожен для локальной разработки. В проде он должен браться из конфига.
        var resetLink = $"http://localhost:5173/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email)}";

        // ИМИТАЦИЯ ОТПРАВКИ ПИСЬМА (Выводим в консоль)
        _logger.LogInformation("===============================================");
        _logger.LogInformation("EMAIL MOCK: Password Reset Link for {Email}", user.Email);
        _logger.LogInformation(resetLink);
        _logger.LogInformation("===============================================");
    }
}