using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Puzzles.Application.DTOs
{
    public record PuzzleResponseDto(
    Guid Id,
    string FenBoardState,
    string SolutionMoves,
    bool IsSolvedByCurrentUser = false
);
}
