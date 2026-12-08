using System.Threading.Tasks;
using ChessBackend.Modules.Auth.Application.DTOs;

namespace ChessBackend.Modules.Auth.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> SignupAsync(SignupRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
}
