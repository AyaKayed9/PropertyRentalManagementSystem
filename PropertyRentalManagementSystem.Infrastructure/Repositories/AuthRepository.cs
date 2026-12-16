using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using PropertyRentalManagementSystem.Infrastructure.Data;

namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly PropertyRentalManagementDBContext _context;
        public AuthRepository(PropertyRentalManagementDBContext context)
        {
            _context = context;
        }
        public Task<User?> GetUserByEmailAsync(string email)
        {
            return _context.Users.AsNoTracking()
                                 .Include(u => u.Roles)
                                 .FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task SaveRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }
        public Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
        {
            return _context.RefreshTokens
                .Include(rt => rt.User)
                .ThenInclude(u => u.Roles)
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }
        public async Task RotateRefreshTokenAsync(RefreshToken newRefreshToken)
        {
            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();
        }
        public async Task RevokeRefreshTokenAsync(RefreshToken refreshToken)
        {
            refreshToken.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
