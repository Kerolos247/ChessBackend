using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using ChessBackend.Modules.Multiplayer.Application.Interfaces;
using ChessBackend.Modules.Multiplayer.Application.Services;
using ChessBackend.Modules.Multiplayer.Domain.Interfaces;
using ChessBackend.Modules.Multiplayer.Infrastructure.Repositories;
using ChessBackend.Modules.Multiplayer.Presentation.Hubs;

namespace ChessBackend.Modules.Multiplayer;

public static class MultiplayerModuleExtensions
{
    public static IServiceCollection AddMultiplayerModule(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddSingleton<IRoomRepository, InMemoryRoomRepository>();
        services.AddSingleton(typeof(IConnectionRepository<>), typeof(ConnectionMapping<>));
        services.AddSingleton(typeof(ConnectionMapping<>));
        services.AddSingleton<IUserConnectionTracker, UserConnectionTracker>();
        services.AddSingleton<IMultiplayerService, MultiplayerService>();

        return services;
    }

    public static IEndpointRouteBuilder MapMultiplayerModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<ChessHub>("/gameHub");
        return endpoints;
    }
}
