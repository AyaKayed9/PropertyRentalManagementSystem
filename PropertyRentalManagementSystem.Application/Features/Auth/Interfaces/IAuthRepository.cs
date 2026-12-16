using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Auth.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task SaveRefreshTokenAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);
        Task RotateRefreshTokenAsync(RefreshToken newRefreshToken);
        Task RevokeRefreshTokenAsync(RefreshToken refreshToken);
    }
}
