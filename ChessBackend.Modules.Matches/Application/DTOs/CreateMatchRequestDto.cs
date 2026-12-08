using ChessBackend.Modules.Matches.Domain.Entities;
namespace ChessBackend.Modules.Matches.Application.DTOs
{
    public record CreateMatchRequestDto(
        MatchResult Result,
        MatchMode Mode
    );
}
