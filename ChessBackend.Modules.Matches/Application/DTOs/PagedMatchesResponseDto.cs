using System.Collections.Generic;

namespace ChessBackend.Modules.Matches.Application.DTOs
{
    public record PagedMatchesResponseDto(
        List<MatchResponseDto> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages,
        bool HasPreviousPage,
        bool HasNextPage);
}
