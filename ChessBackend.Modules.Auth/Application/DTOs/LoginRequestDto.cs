using System.ComponentModel.DataAnnotations;
namespace ChessBackend.Modules.Auth.Application.DTOs
{
    public record LoginRequestDto(
        [Required] string UsernameOrEmail,
        [Required] string Password
    );
}
