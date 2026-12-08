using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Puzzles.Application.DTOs
{
    public record UserPuzzleStatsDto(
    int TotalSolvedPuzzles,
    int TotalAvailablePuzzles);
}
