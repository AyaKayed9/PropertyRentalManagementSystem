namespace PropertyRentalManagementSystem.Application.Features.Auth.DTOs
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public int UserId { get; set; }
        public List<string> UserRoles { get; set; } = new();
        public DateTime ExpirationDate {  get; set; }
    }
}
