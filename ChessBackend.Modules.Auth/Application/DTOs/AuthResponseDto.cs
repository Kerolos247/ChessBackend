namespace ChessBackend.Modules.Auth.Application.DTOs
{
    public record AuthResponseDto(
    bool Succeeded,
    string? Token = null,
    DateTime? ExpiresAtUtc = null,
    Guid? UserId = null,
    string? Username = null,
    string? ErrorMessage = null);

}
