using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ChessBackend.Modules.Puzzles.Application.DTOs
{
    public record CreatePuzzleRequestDto(
     [Required] string FenBoardState,
     [Required] string SolutionMoves
 );

}
