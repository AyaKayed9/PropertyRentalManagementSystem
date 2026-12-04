using PropertyRentalManagementSystem.Domain.Entities;

namespace PropertyRentalManagementSystem.Application.Features.Auth.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}
