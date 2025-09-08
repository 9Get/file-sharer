using MediatR;

namespace FileSharer.Application.Auth.Queries.LoginUser;

public record LoginUserQuery(string Username, string Password) : IRequest<AuthResponseDto>;