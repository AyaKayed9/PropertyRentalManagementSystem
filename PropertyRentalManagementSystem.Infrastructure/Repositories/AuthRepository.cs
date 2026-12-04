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
    }
}
