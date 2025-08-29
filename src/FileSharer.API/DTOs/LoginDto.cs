using System.ComponentModel.DataAnnotations;

namespace FileSharer.API.DTOs;

public record LoginDto([Required] string Username, [Required] string Password);
