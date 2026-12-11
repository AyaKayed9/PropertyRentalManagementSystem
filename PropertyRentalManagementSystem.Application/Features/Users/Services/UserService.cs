using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Application.Features.Users.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Users.Mappings;

namespace PropertyRentalManagementSystem.Application.Features.Users.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IValidator<CreateUserDto> _createValidator;
        private readonly IValidator<UpdateUserDto> _updateValidator;
        private readonly IValidator<UpdateMyProfileDto> _updateMyProfileValidator;
        private readonly IValidator<UpdateUserRolesDto> _updateUserRolesValidator;

        public UserService(IUserRepository userRepository, IValidator<CreateUserDto> createValidator,
                           IValidator<UpdateUserDto> updateValidator,IValidator<UpdateMyProfileDto> updateMyProfileValidator,
                           IValidator<UpdateUserRolesDto> updateUserRolesValidator)
        {
            _userRepository = userRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _updateMyProfileValidator = updateMyProfileValidator;
            _updateUserRolesValidator = updateUserRolesValidator;
        }

        public Task<List<UserDto>> GetAllAsync()
        {
            return _userRepository.GetAllAsync();
        }
        public async Task<UserDto> GetByIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _userRepository.GetByIdAsync(userId);

            if(user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            return user;
        }
        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            var roles = await _userRepository.GetRolesByIdAsync(dto.RoleIds);

            if (roles.Count != dto.RoleIds.Count)
            {
                throw new FluentValidation.ValidationException("One or more role IDs do not exist.");
            }

            var user = dto.ToEntity();
            user.Roles = roles;

            await _userRepository.AddAsync(user);

            return user.ToDto();
        }

        public async Task<bool> UpdateAsync(int userId, UpdateUserDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            await _updateValidator.ValidateAndThrowAsync(dto);

            dto.UpdateEntity(user);

            await _userRepository.UpdateAsync();

            return true;
        }
        public async Task<bool> UpdateStatusAsync(int userId, UpdateUserStatusDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            dto.UpdateEntity(user);

            await _userRepository.UpdateAsync();

            return true;
        }
        public async Task<bool> UpdateProfileAsync(int userId, UpdateMyProfileDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            await _updateMyProfileValidator.ValidateAndThrowAsync(dto);

            dto.UpdateEntity(user);

            await _userRepository.UpdateAsync();

            return true;
        }
        public async Task<bool> UpdateUserRolesAsync(int userId, UpdateUserRolesDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            await _updateUserRolesValidator.ValidateAndThrowAsync(dto);

            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            var roles = await _userRepository.GetRolesByIdAsync(dto.RoleIds);

            if (roles.Count != dto.RoleIds.Count)
            {
                throw new FluentValidation.ValidationException("One or more role IDs do not exist.");
            }

            user.Roles = roles;

            await _userRepository.UpdateAsync();

            return true;
        }

    }
}
