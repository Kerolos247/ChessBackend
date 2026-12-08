using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChessBackend.Modules.Puzzles.Domain.Entities;

namespace ChessBackend.Modules.Puzzles.Domain.Interfaces;

public interface IPuzzleRepository
{
    Task<Puzzle?> GetRandomUnsolvedByUserAsync(Guid userId);
    Task<List<UserPuzzleSolved>> GetSolvedByUserWithPuzzleAsync(Guid userId);
    Task<HashSet<Guid>> GetSolvedPuzzleIdsByUserAsync(Guid userId);
    Task<List<Puzzle>> GetAllAsync(int take = 100);
    Task<Puzzle?> GetByIdAsync(Guid puzzleId);
    Task<bool> ExistsAsync(Guid puzzleId);
    Task<bool> IsSolvedByUserAsync(Guid userId, Guid puzzleId);
    Task AddAsync(Puzzle puzzle);
    Task AddRangeAsync(IEnumerable<Puzzle> puzzles);
    Task AddSolvedAsync(UserPuzzleSolved solved);
    Task<int> GetSolvedCountByUserAsync(Guid userId);
    Task<int> GetTotalCountAsync();
    Task<bool> AnyAsync();
}
