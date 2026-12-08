using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChessBackend.Modules.Matches.Domain.Entities;

namespace ChessBackend.Modules.Matches.Domain.Interfaces;

public interface IMatchRepository
{
    Task AddAsync(Match match);
    Task<(List<Match> Items, int TotalCount)> GetPagedByUserIdAsync(Guid userId, int pageNumber, int pageSize);
    Task<(int Wins, int Losses, int Draws)> GetStatsByUserIdAsync(Guid userId);
}
