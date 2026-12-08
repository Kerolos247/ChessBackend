using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChessBackend.Modules.Auth.Domain.Entities;

namespace ChessBackend.Modules.Auth.Domain.Interfaces;

public interface IUserRepository
{
    Task<AppUser?> FindByEmailAsync(string email);
    Task<AppUser?> FindByUsernameAsync(string username);
    Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAsync(AppUser user, string password);
    Task<bool> CheckPasswordAsync(AppUser user, string password);
    Task<bool> ExistsAsync(Guid userId);
}
