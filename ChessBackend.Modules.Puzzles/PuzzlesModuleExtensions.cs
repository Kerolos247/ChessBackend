using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ChessBackend.Modules.Puzzles.Application.Interfaces;
using ChessBackend.Modules.Puzzles.Application.Services;
using ChessBackend.Modules.Puzzles.Domain.Interfaces;
using ChessBackend.Modules.Puzzles.Infrastructure.Persistence;
using ChessBackend.Modules.Puzzles.Infrastructure.Repositories;

namespace ChessBackend.Modules.Puzzles;

public static class PuzzlesModuleExtensions
{
    public static IServiceCollection AddPuzzlesModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PuzzlesDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPuzzleRepository, PuzzleRepository>();
        services.AddScoped<IPuzzleService, PuzzleService>();
        services.AddScoped<PuzzleSeeder>();

        return services;
    }
}
