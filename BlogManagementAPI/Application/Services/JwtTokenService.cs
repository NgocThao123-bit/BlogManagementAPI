using BlogManagementAPI.Application.Interfaces;
using BlogManagementAPI.Domain.Entities;
using BlogManagementAPI.Domain.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogManagementAPI.Application.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<JwtTokenService> _logger;
        public JwtTokenService(
            IOptions<JwtSettings> jwtSettings,
            ILogger<JwtTokenService> logger)
        {
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }
        public string GenerateToken(User user)
        {
            _logger.LogInformation("JwtTokenService: Generating token for user {UserId}", user.Id);

            // 1. Create claims (user information)
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };
            // 2. Create signing credentials
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. Create JWT
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: creds
            );
            // 4. Write token to string
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            _logger.LogInformation("JwtTokenService: Token generated for user {UserId}", user.Id);

            return tokenString;
        }

    }

}
