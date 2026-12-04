

namespace PropertyRentalManagementSystem.Application.Features.Users.DTOs
{
    public class CreateUserDto
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public List<short> RoleIds { get; set; } = new();


    }
}
