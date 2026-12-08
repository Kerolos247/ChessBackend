using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ChessBackend.Modules.Matches.Application.Interfaces;
using ChessBackend.Modules.Matches.Application.Services;
using ChessBackend.Modules.Matches.Domain.Interfaces;
using ChessBackend.Modules.Matches.Infrastructure.Persistence;
using ChessBackend.Modules.Matches.Infrastructure.Repositories;

namespace ChessBackend.Modules.Matches;

public static class MatchesModuleExtensions
{
    public static IServiceCollection AddMatchesModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MatchesDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IMatchRepository, MatchRepository>();
        services.AddScoped<IMatchService, MatchService>();

        return services;
    }
}
