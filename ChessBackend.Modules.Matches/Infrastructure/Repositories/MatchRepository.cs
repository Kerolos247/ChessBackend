using ChessBackend.Modules.Matches.Domain.Entities;
using ChessBackend.Modules.Matches.Domain.Interfaces;
using ChessBackend.Modules.Matches.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ChessBackend.Modules.Matches.Infrastructure.Repositories;

public class MatchRepository : IMatchRepository
{
    private readonly MatchesDbContext _dbContext;

    public MatchRepository(MatchesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Match match)
    {
        await _dbContext.Matches.AddAsync(match);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<(List<Match> Items, int TotalCount)> GetPagedByUserIdAsync(Guid userId, int pageNumber, int pageSize)
    {
        var query = _dbContext.Matches
            .AsNoTracking()
            .Where(m => m.UserId == userId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(m => m.PlayedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(int Wins, int Losses, int Draws)> GetStatsByUserIdAsync(Guid userId)
    {
        var stats = await _dbContext.Matches
            .Where(m => m.UserId == userId)
            .GroupBy(m => m.UserId)
            .Select(g => new
            {
                Wins = g.Count(x => x.Result == MatchResult.Win),
                Losses = g.Count(x => x.Result == MatchResult.Loss),
                Draws = g.Count(x => x.Result == MatchResult.Draw)
            })
            .FirstOrDefaultAsync();

        if (stats == null)
            return (0, 0, 0);

        return (stats.Wins, stats.Losses, stats.Draws);
    }
}
