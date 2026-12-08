using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ChessBackend.Modules.Auth.Application.DTOs;
using ChessBackend.Modules.Auth.Application.Interfaces;
using ChessBackend.Modules.Auth.Domain.Entities;
using ChessBackend.Modules.Auth.Domain.Interfaces;

namespace ChessBackend.Modules.Auth.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> SignupAsync(SignupRequestDto request)
    {
        var existingByEmail = await _userRepository.FindByEmailAsync(request.Email);
        if (existingByEmail != null)
            return new AuthResponseDto(false, ErrorMessage: "Email is already in use.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Username,
            Email = request.Email
        };

        var (succeeded, errors) = await _userRepository.CreateUserAsync(user, request.Password);
        if (!succeeded)
        {
            var errorMessage = string.Join("; ", errors);
            return new AuthResponseDto(false, ErrorMessage: errorMessage);
        }

        return GenerateJwtResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = request.UsernameOrEmail.Contains('@')
            ? await _userRepository.FindByEmailAsync(request.UsernameOrEmail)
            : await _userRepository.FindByUsernameAsync(request.UsernameOrEmail);

        if (user == null)
            return new AuthResponseDto(false, ErrorMessage: "Invalid credentials.");

        var validPassword = await _userRepository.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
            return new AuthResponseDto(false, ErrorMessage: "Invalid credentials.");

        return GenerateJwtResponse(user);
    }

    public async Task<bool> UserExistsAsync(Guid userId)
    {
        return await _userRepository.ExistsAsync(userId);
    }

    private AuthResponseDto GenerateJwtResponse(AppUser user)
    {
        var jwtSection = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSection["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey is missing in configuration.");
        var issuer = jwtSection["Issuer"] ?? "ChessBackend";
        var audience = jwtSection["Audience"] ?? "ChessWpfClient";
        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var mins) ? mins : 1440;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto(
            Succeeded: true,
            Token: tokenString,
            ExpiresAtUtc: expiresAtUtc,
            UserId: user.Id,
            Username: user.UserName);
    }
}
