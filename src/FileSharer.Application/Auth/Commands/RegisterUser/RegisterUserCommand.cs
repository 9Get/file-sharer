using MediatR;

namespace FileSharer.Application.Auth.Commands.RegisterUser;

public record RegisterUserCommand(string Username, string Email, string Password) : IRequest;