using PropertyRentalManagementSystem.Application.Features.Users.DTOs;
using PropertyRentalManagementSystem.Application.Features.Users.Interfaces;
using PropertyRentalManagementSystem.Application.Features.Users.Mappings;
using PropertyRentalManagementSystem.Application.Features.Users.Validators;

namespace PropertyRentalManagementSystem.Application.Features.Users.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly CreateUserValidator _createUserValidator;
        private readonly UpdateUserValidator _updateUserValidator;
        private readonly UpdateMyProfileValidator _updateMyProfileValidator;


        public UserService(IUserRepository userRepository, CreateUserValidator createuserValidator,
                           UpdateUserValidator updateUserValidator, UpdateMyProfileValidator updateMyProfileValidator)
        {
            _userRepository = userRepository;
            _createUserValidator= createuserValidator;
            _updateUserValidator= updateUserValidator;
            _updateMyProfileValidator= updateMyProfileValidator;
        }

        public Task<List<UserDto>> GetAllAsync()
        {
            return _userRepository.GetAllAsync();
        }
        public Task<UserDto?> GetByIdAsync(int userId)
        {
            return _userRepository.GetByIdAsync(userId);
        }
        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            var validationResult = await _createUserValidator.ValidateAsync(dto);

            if (!validationResult.IsValid) 
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }            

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
            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            var validationResult = await _updateUserValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            dto.UpdateEntity(user);

            await _userRepository.UpdateAsync();

            return true;     
        }
        public async Task<bool> UpdateStatusAsync(int userId, UpdateUserStatusDto dto)
        {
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
            var user = await _userRepository.GetEntityByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            var validationResult = await _updateMyProfileValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

            dto.UpdateEntity(user);

            await _userRepository.UpdateAsync();

            return true;
        }
        public async Task<bool> UpdateUserRolesAsync(int userId, UpdateUserRolesDto dto)
        {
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
