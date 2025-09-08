namespace FileSharer.Application.Auth.Queries;

public record AuthResponseDto(string Token, DateTime Expiration);