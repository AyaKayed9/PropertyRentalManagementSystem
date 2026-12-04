
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Users.Mappings
{
    public static class UserMappingExtensions
    {
        public static User ToEntity(this CreateUserDto dto)
        {
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                Roles = user.Roles.Select(role => role.RoleName).ToList()
            };
        }

        public static void UpdateEntity(this UpdateUserDto dto,User user)
        {
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;            
        }
        public static void UpdateEntity(this UpdateUserStatusDto dto, User user)
        {
            user.IsActive = dto.IsActive;
        }
        public static void UpdateEntity(this UpdateMyProfileDto dto, User user)
        {
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;
        }
        
    }
}
