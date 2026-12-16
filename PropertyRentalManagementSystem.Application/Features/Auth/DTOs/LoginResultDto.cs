namespace PropertyRentalManagementSystem.Application.Features.Auth.DTOs
{
    public class LoginResultDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public int UserId { get; set; }
        public List<string> UserRoles { get; set; } = new();
        public DateTime RefreshTokenExpirationDate { get; set; }
        public DateTime AccessTokenExpirationDate { get; set; }
    }
}