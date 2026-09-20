using MediatR;

namespace FileSharer.Application.Auth.Queries.LoginUser;

public record LoginUserQuery(string Email, string Password, bool RememberMe) : IRequest<AuthResponseDto>;