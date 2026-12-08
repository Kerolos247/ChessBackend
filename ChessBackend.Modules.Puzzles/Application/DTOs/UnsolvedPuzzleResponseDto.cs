using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Puzzles.Application.DTOs
{
    public record UnsolvedPuzzleResponseDto(
      Guid PuzzleId,
      string FenBoardState,
      string SolutionMoves
  );
}
