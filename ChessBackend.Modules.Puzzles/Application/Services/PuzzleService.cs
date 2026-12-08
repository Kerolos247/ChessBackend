using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChessBackend.Modules.Puzzles.Application.DTOs;
using ChessBackend.Modules.Puzzles.Application.Interfaces;
using ChessBackend.Modules.Puzzles.Domain.Entities;
using ChessBackend.Modules.Puzzles.Domain.Interfaces;

namespace ChessBackend.Modules.Puzzles.Application.Services;

public class PuzzleService : IPuzzleService
{
    private readonly IPuzzleRepository _puzzleRepository;

    public PuzzleService(IPuzzleRepository puzzleRepository)
    {
        _puzzleRepository = puzzleRepository;
    }

    public async Task<UnsolvedPuzzleResponseDto?> GetRandomUnsolvedPuzzleAsync(Guid userId)
    {
        var puzzle = await _puzzleRepository.GetRandomUnsolvedByUserAsync(userId);
        if (puzzle == null)
            return null;

        return new UnsolvedPuzzleResponseDto(
            puzzle.Id,
            puzzle.FenBoardState,
            puzzle.SolutionMoves);
    }

    public async Task<List<SolvedPuzzleItemDto>> GetSolvedPuzzlesAsync(Guid userId)
    {
        var solved = await _puzzleRepository.GetSolvedByUserWithPuzzleAsync(userId);
        return solved
            .Select(ups => new SolvedPuzzleItemDto(
                ups.PuzzleId,
                ups.Puzzle.FenBoardState,
                ups.Puzzle.SolutionMoves,
                ups.SolvedAtUtc))
            .ToList();
    }

    public async Task<List<PuzzleResponseDto>> GetAllPuzzlesAsync(Guid? currentUserId)
    {
        var solvedPuzzleIds = currentUserId.HasValue
            ? await _puzzleRepository.GetSolvedPuzzleIdsByUserAsync(currentUserId.Value)
            : new HashSet<Guid>();

        var puzzles = await _puzzleRepository.GetAllAsync(100);

        return puzzles
            .Select(p => new PuzzleResponseDto(
                p.Id,
                p.FenBoardState,
                p.SolutionMoves,
                solvedPuzzleIds.Contains(p.Id)))
            .ToList();
    }

    public async Task<PuzzleResponseDto?> GetPuzzleByIdAsync(Guid puzzleId, Guid? currentUserId)
    {
        var puzzle = await _puzzleRepository.GetByIdAsync(puzzleId);
        if (puzzle == null)
            return null;

        bool isSolved = currentUserId.HasValue &&
            await _puzzleRepository.IsSolvedByUserAsync(currentUserId.Value, puzzleId);

        return new PuzzleResponseDto(puzzle.Id, puzzle.FenBoardState, puzzle.SolutionMoves, isSolved);
    }

    public async Task<PuzzleResponseDto> CreatePuzzleAsync(CreatePuzzleRequestDto request)
    {
        var puzzle = new Puzzle
        {
            Id = Guid.NewGuid(),
            FenBoardState = request.FenBoardState,
            SolutionMoves = request.SolutionMoves
        };

        await _puzzleRepository.AddAsync(puzzle);

        return new PuzzleResponseDto(puzzle.Id, puzzle.FenBoardState, puzzle.SolutionMoves, false);
    }

    public async Task<bool> MarkPuzzleAsSolvedAsync(Guid userId, Guid puzzleId)
    {
        var puzzleExists = await _puzzleRepository.ExistsAsync(puzzleId);
        if (!puzzleExists)
            return false;

        var alreadySolved = await _puzzleRepository.IsSolvedByUserAsync(userId, puzzleId);

        if (!alreadySolved)
        {
            await _puzzleRepository.AddSolvedAsync(new UserPuzzleSolved
            {
                UserId = userId,
                PuzzleId = puzzleId,
                SolvedAtUtc = DateTime.UtcNow
            });
        }

        return true;
    }

    public async Task<UserPuzzleStatsDto> GetUserPuzzleStatsAsync(Guid userId)
    {
        var solvedCount = await _puzzleRepository.GetSolvedCountByUserAsync(userId);
        var totalCount = await _puzzleRepository.GetTotalCountAsync();

        return new UserPuzzleStatsDto(solvedCount, totalCount);
    }
}
