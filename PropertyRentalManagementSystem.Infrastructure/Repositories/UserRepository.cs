using Microsoft.EntityFrameworkCore;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Application.Features.Users.Interfaces;
using PropertyRentalManagementSystem.Domain.Entities;
using PropertyRentalManagementSystem.Infrastructure.Data;

namespace PropertyRentalManagementSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PropertyRentalManagementDBContext _context;
        public UserRepository(PropertyRentalManagementDBContext context) 
        {
            _context = context;
        }
        public Task<List<UserDto>> GetAllAsync()
        {
            return _context.Users.Select(u => new UserDto
                         {
                             UserId = u.UserId,
                             FirstName = u.FirstName,
                             LastName = u.LastName,
                             Email = u.Email,
                             PhoneNumber = u.PhoneNumber,
                             CreatedAt = u.CreatedAt,
                             IsActive = u.IsActive,
                             Roles = u.Roles.Select(r => r.RoleName).ToList()
                         }).ToListAsync();
                            
        }     
        public Task<UserDto?> GetByIdAsync(int userId)
        {
            return _context.Users.Where(u => userId == u.UserId)
                         .Select(u => new UserDto
                         {
                             UserId = u.UserId,
                             FirstName = u.FirstName,
                             LastName = u.LastName,
                             Email = u.Email,
                             PhoneNumber = u.PhoneNumber,
                             CreatedAt = u.CreatedAt,
                             IsActive = u.IsActive,
                             Roles = u.Roles.Select(r => r.RoleName).ToList()
                         }).FirstOrDefaultAsync();
        }
        public Task<List<Role>> GetRolesByIdAsync(List<short> roleIds)
        {
            return _context.Roles.Where(role => roleIds.Contains(role.RoleId)).ToListAsync();
        }
        public Task AddAsync(User user)
        {
            _context.Users.Add(user);
            return _context.SaveChangesAsync();
        }
        public Task<User?> GetEntityByIdAsync(int userId)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }
        public Task UpdateAsync()
        {
            return _context.SaveChangesAsync();
        }          
     
    }
}
