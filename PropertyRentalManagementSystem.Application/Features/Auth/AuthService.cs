using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace PropertyRentalManagementSystem.Application.Features.Auth
{
    public class AuthService
    {
        private readonly IAccessTokenGenerator _accessTokenGenerator;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly RefreshTokenSettings _refreshTokenSettings;
        private readonly IAuthRepository _authRepository;
        private readonly IValidator<LoginRequestDto> _validator;
        public AuthService(IAccessTokenGenerator accessTokenGenerator,
                           IAuthRepository authRepository,
                           IValidator<LoginRequestDto> validator,
                           IRefreshTokenGenerator refreshTokenGenerator,
                           IOptions<RefreshTokenSettings> refreshTokenSettings)
        {
            _accessTokenGenerator = accessTokenGenerator;
            _authRepository = authRepository;
            _validator = validator;
            _refreshTokenGenerator = refreshTokenGenerator;
            _refreshTokenSettings = refreshTokenSettings.Value;
        }
        private static string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);
            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }
        public async Task<LoginResultDto> LoginAsync(LoginRequestDto dto)
        {
            await _validator.ValidateAndThrowAsync(dto);

            var user = await _authRepository.GetUserByEmailAsync(dto.Email);

            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("Your account is inactive.");
            }

            if (user.PasswordHash == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var roles = user.Roles.Select(r => r.RoleName).ToList();

            var generatedToken = _accessTokenGenerator.GenerateToken(user.UserId, roles);
            var refreshToken = _refreshTokenGenerator.GenerateToken();

            var createdAt = DateTime.UtcNow;

            var refreshTokenExpirationDate = createdAt.AddDays(
                _refreshTokenSettings.ExpirationInDays);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.UserId,
                TokenHash = HashRefreshToken(refreshToken),
                CreatedAt = createdAt,
                ExpiresAt = refreshTokenExpirationDate,
                RevokedAt = null
            };

            await _authRepository.SaveRefreshTokenAsync(refreshTokenEntity);

            return new LoginResultDto
            {
                AccessToken = generatedToken.AccessToken,
                RefreshToken = refreshToken,
                UserId = user.UserId,
                UserRoles = roles,
                AccessTokenExpirationDate = generatedToken.ExpirationDate,
                RefreshTokenExpirationDate = refreshTokenExpirationDate,                
            };

        }
        public async Task<LoginResultDto> RefreshAsync(string refreshToken)
        {
            var tokenHash = HashRefreshToken(refreshToken);
            var storedRefreshToken = await _authRepository.GetRefreshTokenAsync(tokenHash);

            if (storedRefreshToken == null)
            {
                throw new UnauthorizedAccessException("Invalid or expired session.");
            }
            if (storedRefreshToken.RevokedAt != null)
            {
                throw new UnauthorizedAccessException("Invalid or expired session.");
            }
            if (storedRefreshToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid or expired session.");
            }
            if (!storedRefreshToken.User.IsActive)
            {
                throw new UnauthorizedAccessException("Your account is inactive.");
            }

            var roles = storedRefreshToken.User.Roles.Select(r => r.RoleName).ToList();

            var generatedToken = _accessTokenGenerator.GenerateToken(storedRefreshToken.User.UserId, roles);

            var newRefreshToken = _refreshTokenGenerator.GenerateToken();
            var now = DateTime.UtcNow;

            var newRefreshTokenExpirationDate = now.AddDays(_refreshTokenSettings.ExpirationInDays);
            storedRefreshToken.RevokedAt = now;

            var newRefreshTokenEntity = new RefreshToken
            {
                UserId = storedRefreshToken.UserId,
                TokenHash = HashRefreshToken(newRefreshToken),
                CreatedAt = now,
                ExpiresAt = newRefreshTokenExpirationDate,
                RevokedAt = null
            };

            await _authRepository.RotateRefreshTokenAsync(newRefreshTokenEntity);
            return new LoginResultDto
            {
                AccessToken = generatedToken.AccessToken,
                RefreshToken = newRefreshToken,
                UserId = storedRefreshToken.UserId,
                UserRoles = roles,
                AccessTokenExpirationDate = generatedToken.ExpirationDate,
                RefreshTokenExpirationDate = newRefreshTokenExpirationDate
            };
        }
        public async Task LogoutAsync(string refreshToken)
        {
            var tokenHash = HashRefreshToken(refreshToken);

            var storedRefreshToken = await _authRepository.GetRefreshTokenAsync(tokenHash);

            if (storedRefreshToken == null || storedRefreshToken.RevokedAt != null)
            {
                return;
            }

            await _authRepository.RevokeRefreshTokenAsync(storedRefreshToken);
        }

    }
}
