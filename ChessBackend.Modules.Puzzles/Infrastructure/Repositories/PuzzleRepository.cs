using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ChessBackend.Modules.Puzzles.Domain.Entities;
using ChessBackend.Modules.Puzzles.Domain.Interfaces;
using ChessBackend.Modules.Puzzles.Infrastructure.Persistence;

namespace ChessBackend.Modules.Puzzles.Infrastructure.Repositories;

public class PuzzleRepository : IPuzzleRepository
{
    private readonly PuzzlesDbContext _dbContext;

    public PuzzleRepository(PuzzlesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Puzzle?> GetRandomUnsolvedByUserAsync(Guid userId)
    {
        return await _dbContext.Puzzles
            .AsNoTracking()
            .Where(p => !_dbContext.UserPuzzlesSolved
                .Any(ups => ups.UserId == userId && ups.PuzzleId == p.Id))
            .OrderBy(x => Guid.NewGuid())
            .FirstOrDefaultAsync();
    }

    public async Task<List<UserPuzzleSolved>> GetSolvedByUserWithPuzzleAsync(Guid userId)
    {
        return await _dbContext.UserPuzzlesSolved
            .AsNoTracking()
            .Include(ups => ups.Puzzle)
            .Where(ups => ups.UserId == userId)
            .OrderByDescending(ups => ups.SolvedAtUtc)
            .ToListAsync();
    }

    public async Task<HashSet<Guid>> GetSolvedPuzzleIdsByUserAsync(Guid userId)
    {
        return await _dbContext.UserPuzzlesSolved
            .AsNoTracking()
            .Where(ups => ups.UserId == userId)
            .Select(ups => ups.PuzzleId)
            .ToHashSetAsync();
    }

    public async Task<List<Puzzle>> GetAllAsync(int take = 100)
    {
        return await _dbContext.Puzzles
            .AsNoTracking()
            .Take(take)
            .ToListAsync();
    }

    public async Task<Puzzle?> GetByIdAsync(Guid puzzleId)
    {
        return await _dbContext.Puzzles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == puzzleId);
    }

    public async Task<bool> ExistsAsync(Guid puzzleId)
    {
        return await _dbContext.Puzzles.AnyAsync(p => p.Id == puzzleId);
    }

    public async Task<bool> IsSolvedByUserAsync(Guid userId, Guid puzzleId)
    {
        return await _dbContext.UserPuzzlesSolved
            .AsNoTracking()
            .AnyAsync(ups => ups.UserId == userId && ups.PuzzleId == puzzleId);
    }

    public async Task AddAsync(Puzzle puzzle)
    {
        _dbContext.Puzzles.Add(puzzle);
        await _dbContext.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Puzzle> puzzles)
    {
        await _dbContext.Puzzles.AddRangeAsync(puzzles);
        await _dbContext.SaveChangesAsync();
    }

    public async Task AddSolvedAsync(UserPuzzleSolved solved)
    {
        _dbContext.UserPuzzlesSolved.Add(solved);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> GetSolvedCountByUserAsync(Guid userId)
    {
        return await _dbContext.UserPuzzlesSolved
            .AsNoTracking()
            .CountAsync(ups => ups.UserId == userId);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _dbContext.Puzzles
            .AsNoTracking()
            .CountAsync();
    }

    public async Task<bool> AnyAsync()
    {
        return await _dbContext.Puzzles.AnyAsync();
    }
}
