namespace ChessBackend.Modules.Multiplayer.Application.DTOs;

public record ChessMoveDto(
    string RoomCode,
    string From,
    string To,
    string? Promotion
);
