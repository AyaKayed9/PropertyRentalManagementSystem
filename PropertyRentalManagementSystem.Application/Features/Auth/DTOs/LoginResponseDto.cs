namespace PropertyRentalManagementSystem.Application.Features.Auth.DTOs
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }
        public List<string> UserRoles { get; set; } = new();
        public DateTime AccessTokenExpirationDate { get; set; }
    }
}
