using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Users.Interfaces
{
    public interface IUserRepository
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int userId);
        Task<List<Role>> GetRolesByIdAsync(List<short> roleIds);
        Task AddAsync(User user);
        Task<User?> GetEntityByIdAsync(int userId);
        Task UpdateAsync();      
    }
}
