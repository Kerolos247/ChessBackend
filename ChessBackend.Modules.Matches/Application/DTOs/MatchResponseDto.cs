using ChessBackend.Modules.Matches.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessBackend.Modules.Matches.Application.DTOs
{
    public record MatchResponseDto(
    Guid Id,
    MatchResult Result,
    MatchMode Mode,
    DateTime PlayedAtUtc);

}
