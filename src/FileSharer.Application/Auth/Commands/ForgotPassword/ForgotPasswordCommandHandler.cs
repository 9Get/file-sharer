using FileSharer.Application.Common.Interfaces;
using FileSharer.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FileSharer.Application.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
{
    private readonly UserManager<User> _userManager;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public ForgotPasswordCommandHandler(UserManager<User> userManager, ILogger<ForgotPasswordCommandHandler> logger, IEmailService emailService, IConfiguration configuration)
    {
        _userManager = userManager;
        _logger = logger;
        _emailService = emailService;
        _configuration = configuration;
    }

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            _logger.LogWarning("Password reset requested for non-existent email: {Email}", request.Email);
            return;
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var frontendUrl = _configuration["FRONTEND_URL"] ?? "http://localhost:5173";
        
        var resetLink = $"{frontendUrl}/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email!)}";

        var htmlBody = $@"
            <h2>Reset Your Password</h2>
            <p>Hi {user.UserName},</p>
            <p>You requested to reset your password. Please click the button below to choose a new password:</p>
            <p>
                <a href='{resetLink}' style='background-color: #3b82f6; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px; display: inline-block;'>
                    Reset Password
                </a>
            </p>
            <p>If you didn't request this, you can safely ignore this email.</p>
        ";

        await _emailService.SendEmailAsync(user.Email!, "Reset your FileShare password", htmlBody, cancellationToken);

        _logger.LogInformation("Password reset email sent to {Email}", user.Email);
    }
}