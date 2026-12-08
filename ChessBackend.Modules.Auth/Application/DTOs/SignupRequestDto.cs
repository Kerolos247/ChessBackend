using System.ComponentModel.DataAnnotations;
namespace ChessBackend.Modules.Auth.Application.DTOs
{
    public record SignupRequestDto(
        [Required, MinLength(3), MaxLength(32)] string Username,
        [Required, EmailAddress] string Email,
        [Required, MinLength(6)] string Password
    );
}
