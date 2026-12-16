using PropertyRentalManagementSystem.Application.Features.Auth.Interfaces;
using System.Security.Cryptography;

namespace PropertyRentalManagementSystem.Infrastructure.Authentication;

public class RefreshTokenGenerator: IRefreshTokenGenerator
{
    public string GenerateToken()
    {
        var bytes = new byte[64];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        return Convert.ToBase64String(bytes);
    }
}