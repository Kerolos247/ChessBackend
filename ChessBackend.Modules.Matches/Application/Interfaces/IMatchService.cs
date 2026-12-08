using System;
using System.Threading.Tasks;
using ChessBackend.Modules.Matches.Application.DTOs;

namespace ChessBackend.Modules.Matches.Application.Interfaces;

public interface IMatchService
{
    Task<MatchResponseDto> RecordMatchAsync(Guid userId, CreateMatchRequestDto request);
    Task<PagedMatchesResponseDto> GetUserMatchesAsync(Guid userId, int pageNumber = 1, int pageSize = 20);
    Task<UserMatchStatsDto> GetUserStatsAsync(Guid userId);
}
