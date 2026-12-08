using System;
using ChessBackend.Modules.Multiplayer.Application.Interfaces;
using ChessBackend.Modules.Multiplayer.Domain.Entities;
using ChessBackend.Modules.Multiplayer.Domain.Interfaces;

namespace ChessBackend.Modules.Multiplayer.Application.Services;

public class MultiplayerService : IMultiplayerService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IUserConnectionTracker _connectionTracker;

    public MultiplayerService(
        IRoomRepository roomRepository,
        IUserConnectionTracker connectionTracker)
    {
        _roomRepository = roomRepository;
        _connectionTracker = connectionTracker;
    }

    public string? RegisterUserConnection(string userId, string newConnectionId)
    {
        string? displacedConnectionId = null;

        if (_connectionTracker.TryGetConnection(userId, out string? oldConnectionId) &&
            !string.IsNullOrEmpty(oldConnectionId) &&
            oldConnectionId != newConnectionId)
        {
            displacedConnectionId = oldConnectionId;
        }

        _connectionTracker.AddOrUpdate(userId, newConnectionId);
        return displacedConnectionId;
    }

    public void UnregisterConnection(string connectionId)
    {
        _connectionTracker.RemoveByConnectionId(connectionId);
    }

    public string CreateRoom(string connectionId)
    {
        string roomCode;
        do
        {
            roomCode = Guid.NewGuid().ToString()[..6].ToUpper();
        } while (_roomRepository.ContainsRoom(roomCode));

        var room = new ChessRoom
        {
            RoomCode = roomCode,
            WhitePlayerConnectionId = connectionId
        };

        _roomRepository.SaveRoom(room);
        return roomCode;
    }

    public bool JoinRoom(string roomCode, string connectionId)
    {
        var room = _roomRepository.GetByCode(roomCode);
        if (room != null && !room.IsFull)
        {
            room.BlackPlayerConnectionId = connectionId;
            return true;
        }

        return false;
    }

    public string? RemovePlayerFromRoom(string connectionId)
    {
        var room = _roomRepository.FindByPlayerConnectionId(connectionId);
        if (room != null)
        {
            _roomRepository.RemoveRoom(room.RoomCode);
            return room.RoomCode;
        }

        return null;
    }
}
