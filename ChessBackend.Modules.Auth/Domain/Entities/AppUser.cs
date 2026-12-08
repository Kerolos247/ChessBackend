using System;
using Microsoft.AspNetCore.Identity;

namespace ChessBackend.Modules.Auth.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
