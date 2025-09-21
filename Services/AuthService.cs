using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Models.Entities;
using AngularDemoAPI.Services.Interfaces;
using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Helpers;
using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Models.Entities;
using AngularDemoAPI.Services.Interfaces;
using System.Security.Cryptography;

namespace AngularDemoAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginRequestDto loginRequest)
        {
            try
            {
                var user = await _userRepository.GetUserByEmailAsync(loginRequest.Email);

                if (user == null)
                {
                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = "Invalid email or password"
                    };
                }

                if (!PasswordHasher.VerifyPassword(loginRequest.Password, user.PasswordHash))
                {
                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = "Invalid email or password"
                    };
                }

                if (!user.IsActive)
                {
                    return new LoginResponseDto
                    {
                        Success = false,
                        Message = "Account is inactive"
                    };
                }

                var token = _tokenService.GenerateToken(user.Email, user.UserId);
                var expireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]);

                await _userRepository.UpdateLastLoginAsync(user.UserId);

                return new LoginResponseDto
                {
                    Success = true,
                    Token = token,
                    Email = user.Email,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes),
                    Message = "Login successful"
                };
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication");
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "An error occurred during authentication"
                };
            }
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            try
            {
                var salt = PasswordHasher.GenerateSalt();
                var hashedPassword = PasswordHasher.HashPassword(request.Password);

                var user = new User
                {
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    ContactNumber = request.ContactNumber,
                    PasswordHash = hashedPassword,
                    Salt = salt,
                    IsActive = true
                };

                await _userRepository.CreateUserAsync(user);

                return new RegisterResponseDto
                {
                    Success = true,
                    Message = "Registration successful",
                    Email = request.Email
                };
            }
            catch (InvalidOperationException ex) when (ex.Message == "User already exists.")
            {
                _logger.LogInformation("Registration failed: {Message}", ex.Message);

                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "User already exists."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");

                return new RegisterResponseDto
                {
                    Success = false,
                    Message = "An unexpected error occurred during registration."
                };
            }
        }

        //public async Task<RefreshTokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        //{
        //    var user = await _userRepository.GetUserByRefreshTokenAsync(request.RefreshToken);

        //    if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
        //    {
        //        return new RefreshTokenResponseDto
        //        {
        //            Success = false,
        //            Message = "Invalid or expired refresh token"
        //        };
        //    }

        //    var newJwt = _tokenService.GenerateToken(user.Email, user.UserId);
        //    var newRefresh = GenerateRefreshToken();
        //    var refreshExpiry = DateTime.UtcNow.AddDays(7);

        //    await _userRepository.UpdateRefreshTokenAsync(user.UserId, newRefresh, refreshExpiry);

        //    return new RefreshTokenResponseDto
        //    {
        //        Success = true,
        //        Token = newJwt,
        //        RefreshToken = newRefresh,
        //        ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:ExpireMinutes"])),
        //        Message = "Token refreshed"
        //    };
        //}

        //private string GenerateRefreshToken()
        //{
        //    var randomBytes = new byte[64];
        //    using var rng = RandomNumberGenerator.Create();
        //    rng.GetBytes(randomBytes);
        //    return Convert.ToBase64String(randomBytes);
        //}
    }
}
