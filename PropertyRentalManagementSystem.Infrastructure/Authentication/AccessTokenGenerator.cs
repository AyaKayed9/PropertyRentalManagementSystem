using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PropertyRentalManagementSystem.Infrastructure.Authentication
{
    public class AccessTokenGenerator : IAccessTokenGenerator
    {
        public readonly JwtSettings _jwtSettings;
        public AccessTokenGenerator(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }
        public GeneratedTokenDto GenerateToken(int userId, List<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
            }
            var expirationDate = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);
            var token = new JwtSecurityToken(
                                            issuer: _jwtSettings.Issuer,
                                            audience: _jwtSettings.Audience,
                                            claims: claims,
                                            expires: expirationDate,
                                            signingCredentials: credentials);

            var tokenHandler = new JwtSecurityTokenHandler();

            return new GeneratedTokenDto
            {
                AccessToken = tokenHandler.WriteToken(token),
                ExpirationDate = expirationDate
            };
        }
    }
}
