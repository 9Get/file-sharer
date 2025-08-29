namespace FileSharer.API.DTOs;

public record AuthResponseDto(string Token, DateTime Expiration);
