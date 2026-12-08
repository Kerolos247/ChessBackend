using System;
using System.Linq;
using System.Threading.Tasks;
using ChessBackend.Modules.Matches.Application.DTOs;
using ChessBackend.Modules.Matches.Application.Interfaces;
using ChessBackend.Modules.Matches.Domain.Entities;
using ChessBackend.Modules.Matches.Domain.Interfaces;

namespace ChessBackend.Modules.Matches.Application.Services;

public class MatchService : IMatchService
{
    private readonly IMatchRepository _matchRepository;

    public MatchService(IMatchRepository matchRepository)
    {
        _matchRepository = matchRepository;
    }

    public async Task<MatchResponseDto> RecordMatchAsync(Guid userId, CreateMatchRequestDto request)
    {
        var match = new Match
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Result = request.Result,
            Mode = request.Mode,
            PlayedAtUtc = DateTime.UtcNow
        };

        await _matchRepository.AddAsync(match);

        return new MatchResponseDto(match.Id, match.Result, match.Mode, match.PlayedAtUtc);
    }

    public async Task<PagedMatchesResponseDto> GetUserMatchesAsync(Guid userId, int pageNumber = 1, int pageSize = 20)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 20;
        else if (pageSize > 100)
            pageSize = 100;

        var (matches, totalCount) = await _matchRepository.GetPagedByUserIdAsync(userId, pageNumber, pageSize);

        var items = matches
            .Select(m => new MatchResponseDto(m.Id, m.Result, m.Mode, m.PlayedAtUtc))
            .ToList();

        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedMatchesResponseDto(
            Items: items,
            PageNumber: pageNumber,
            PageSize: pageSize,
            TotalCount: totalCount,
            TotalPages: totalPages,
            HasPreviousPage: pageNumber > 1,
            HasNextPage: pageNumber < totalPages);
    }

    public async Task<UserMatchStatsDto> GetUserStatsAsync(Guid userId)
    {
        var (wins, losses, draws) = await _matchRepository.GetStatsByUserIdAsync(userId);
        return new UserMatchStatsDto(wins + losses + draws, wins, losses, draws);
    }
}
