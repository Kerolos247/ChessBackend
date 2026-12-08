using System.Collections.Concurrent;
using System.Linq;
using ChessBackend.Modules.Multiplayer.Domain.Entities;
using ChessBackend.Modules.Multiplayer.Domain.Interfaces;

namespace ChessBackend.Modules.Multiplayer.Infrastructure.Repositories;

public class InMemoryRoomRepository : IRoomRepository
{
    private readonly ConcurrentDictionary<string, ChessRoom> _rooms = new();

    public bool ContainsRoom(string roomCode)
    {
        return _rooms.ContainsKey(roomCode);
    }

    public void SaveRoom(ChessRoom room)
    {
        _rooms[room.RoomCode] = room;
    }

    public ChessRoom? GetByCode(string roomCode)
    {
        _rooms.TryGetValue(roomCode, out var room);
        return room;
    }

    public ChessRoom? FindByPlayerConnectionId(string connectionId)
    {
        return _rooms.Values.FirstOrDefault(r =>
            r.WhitePlayerConnectionId == connectionId || r.BlackPlayerConnectionId == connectionId);
    }

    public bool RemoveRoom(string roomCode)
    {
        return _rooms.TryRemove(roomCode, out _);
    }
}
