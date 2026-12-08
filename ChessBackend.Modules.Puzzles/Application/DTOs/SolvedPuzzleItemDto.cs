using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Puzzles.Application.DTOs
{
    public record SolvedPuzzleItemDto(
     Guid PuzzleId,
     string FenBoardState,
     string SolutionMoves,
     DateTime SolvedAtUtc);
}
