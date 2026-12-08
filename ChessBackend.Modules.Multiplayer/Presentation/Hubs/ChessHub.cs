using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ChessBackend.Modules.Multiplayer.Application.DTOs;
using ChessBackend.Modules.Multiplayer.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ChessBackend.Modules.Multiplayer.Presentation.Hubs;

public class ChessHub : Hub
{
    private readonly IMultiplayerService _multiplayerService;

    public ChessHub(IMultiplayerService multiplayerService)
    {
        _multiplayerService = multiplayerService;
    }

    public override async Task OnConnectedAsync()
    {
        string? userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Context.User?.FindFirstValue("sub")
                      ?? Context.GetHttpContext()?.Request.Query["userId"].ToString();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            string? oldConnectionId = _multiplayerService.RegisterUserConnection(userId, Context.ConnectionId);
            if (!string.IsNullOrEmpty(oldConnectionId))
            {
                await Clients.Client(oldConnectionId).SendAsync("ForceLogout", "Your account was accessed from another device.");
            }
        }

        await base.OnConnectedAsync();
    }

    public async Task<string> CreateRoom()
    {
        string roomCode = _multiplayerService.CreateRoom(Context.ConnectionId);

        await Groups.AddToGroupAsync(Context.ConnectionId, roomCode);

        return roomCode;
    }

    public async Task<bool> JoinRoom(string roomCode)
    {
        bool joined = _multiplayerService.JoinRoom(roomCode, Context.ConnectionId);

        if (joined)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomCode);

            await Clients.Group(roomCode).SendAsync("GameStarted");
            return true;
        }

        return false;
    }

    public async Task SendMove(ChessMoveDto move)
    {
        Console.WriteLine($"[MOVE RECEIVED] Room: {move.RoomCode} | From: {move.From} -> To: {move.To}");

        await Clients.OthersInGroup(move.RoomCode).SendAsync("ReceiveMove", move);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _multiplayerService.UnregisterConnection(Context.ConnectionId);

        string? roomCode = _multiplayerService.RemovePlayerFromRoom(Context.ConnectionId);

        if (!string.IsNullOrEmpty(roomCode))
        {
            await Clients.Group(roomCode).SendAsync("PlayerDisconnected");
        }

        await base.OnDisconnectedAsync(exception);
    }
}
