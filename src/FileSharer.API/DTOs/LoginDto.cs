using System.ComponentModel.DataAnnotations;

namespace FileSharer.API.Controllers;

public record LoginDto([Required] string Username, [Required] string Password);
