using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
    }
}
