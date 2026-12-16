namespace PropertyRentalManagementSystem.Application.Features.Auth.Interfaces
{
    public interface IRefreshTokenGenerator
    {
        string GenerateToken();
    }
}