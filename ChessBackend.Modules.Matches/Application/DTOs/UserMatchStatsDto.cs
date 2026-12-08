using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Matches.Application.DTOs
{
    public record UserMatchStatsDto(
     int TotalMatches,
     int Wins,
     int Losses,
     int Draws);
}
