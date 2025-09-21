using AngularDemoAPI.Models;
using AngularDemoAPI.Models.DTOs;

namespace AngularDemoAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AuthenticateAsync(LoginRequestDto loginRequest);
        Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request);
        //Task<RefreshTokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);
        //Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
    }
}
