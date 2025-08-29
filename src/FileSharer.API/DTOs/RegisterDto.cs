using System.ComponentModel.DataAnnotations;

namespace FileSharer.API.DTOs;

public record RegisterDto([Required] string Username, [Required] string Email, [Required] string Password);
