using FluentValidation;
using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;
using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;


namespace PropertyRentalManagementSystem.Application.Features.Auth.Services
{
    public class AuthService : IAuthService
    {
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IAuthRepository _authRepository;
        private readonly IValidator<LoginRequestDto> _validator;
        
        public AuthService(IJwtTokenGenerator jwtTokenGenerator, IAuthRepository authRepository,
                           IValidator<LoginRequestDto> validator)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _authRepository = authRepository;
            _validator = validator;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var validationResult = await _validator.ValidateAsync(dto);
            if(!validationResult.IsValid)
            {
                throw new FluentValidation.ValidationException(validationResult.Errors);
            }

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

            var generatedToken = _jwtTokenGenerator.GenerateToken(user.UserId, roles);

            return new LoginResponseDto
            {
                AccessToken = generatedToken.AccessToken,
                UserId = user.UserId,
                UserRoles = roles,
                ExpirationDate = generatedToken.ExpirationDate
            };

        }
    }
}
