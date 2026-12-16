using PropertyRentalManagementSystem.Application.Features.Auth.DTOs;

namespace PropertyRentalManagementSystem.Application.Features.Auth.Interfaces
{
    public interface IAccessTokenGenerator
    {
        GeneratedTokenDto GenerateToken(int userId, List<string> roles);
    }
}
