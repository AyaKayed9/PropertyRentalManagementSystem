

using PropertyRentalManagementSystem.Application.Features.Users.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Users.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int userId);
        Task<UserDto> CreateAsync(CreateUserDto dto);
        Task<bool> UpdateAsync(int userId, UpdateUserDto dto);
        Task<bool> UpdateStatusAsync(int userId, UpdateUserStatusDto dto);
        Task<bool> UpdateProfileAsync(int userId, UpdateMyProfileDto dto);
        Task<bool> UpdateUserRolesAsync(int userId, UpdateUserRolesDto dto);
    }
}
