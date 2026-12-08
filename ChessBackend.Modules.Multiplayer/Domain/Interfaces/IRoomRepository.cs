using ChessBackend.Modules.Multiplayer.Domain.Entities;

namespace ChessBackend.Modules.Multiplayer.Domain.Interfaces;

public interface IRoomRepository
{
    bool ContainsRoom(string roomCode);
    void SaveRoom(ChessRoom room);
    ChessRoom? GetByCode(string roomCode);
    ChessRoom? FindByPlayerConnectionId(string connectionId);
    bool RemoveRoom(string roomCode);
}
