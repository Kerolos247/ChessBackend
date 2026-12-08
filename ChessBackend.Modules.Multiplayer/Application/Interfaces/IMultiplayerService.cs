namespace ChessBackend.Modules.Multiplayer.Application.Interfaces;

public interface IMultiplayerService
{
    string? RegisterUserConnection(string userId, string newConnectionId);
    void UnregisterConnection(string connectionId);
    string CreateRoom(string connectionId);
    bool JoinRoom(string roomCode, string connectionId);
    string? RemovePlayerFromRoom(string connectionId);
}
