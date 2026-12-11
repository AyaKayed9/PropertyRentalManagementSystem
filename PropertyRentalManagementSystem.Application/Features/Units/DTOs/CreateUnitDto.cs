namespace PropertyRentalManagementSystem.Application.Features.Units.DTOs
{
    public class CreateUnitDto
    {
        public int PropertyId { get; set; }
        public int PropertySubTypeId { get; set; }
        public string UnitNumber { get; set; } = null!;
        public decimal? AreaSize { get; set; }
        public byte? Bedrooms { get; set; }
        public byte? Bathrooms { get; set; }
        public decimal MonthlyRent { get; set; }
        public string? Description { get; set; }
    }
}
