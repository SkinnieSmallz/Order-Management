using AngularDemoAPI.Configuration;
using AngularDemoAPI.Helpers;
using AngularDemoAPI.Services.Interfaces;
using AngularDemoAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AngularDemoAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<TokenService> _logger;
        private readonly JwtSettings _jwtSettings; // add

        public TokenService(/*IConfiguration configuration,*/IOptions<JwtSettings> jwtSettings, ILogger<TokenService> logger)
        {
            //_configuration = configuration;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public string GenerateToken(string email, int userId)
        {
            try
            {
                if (string.IsNullOrEmpty(_jwtSettings.SecretKey))
                    throw new InvalidOperationException("JWT SecretKey is not configured.");

                var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);
                var tokenHandler = new JwtSecurityTokenHandler();
                //var tokenHandler = new JwtSecurityTokenHandler();
                //var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not found"));
                //var issuer = _configuration["Jwt:Issuer"];
                //var audience = _configuration["Jwt:Audience"];
                //var expireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
                };

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.TokenExpirationInMinutes),
                    Issuer = _jwtSettings.Issuer,
                    Audience = _jwtSettings.Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT token");
                throw;
            }
        }
    }
}
