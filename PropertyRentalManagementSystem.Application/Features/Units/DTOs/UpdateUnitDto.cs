namespace PropertyRentalManagementSystem.Application.Features.Units.DTOs
{
    public class UpdateUnitDto
    {        
        public string UnitNumber { get; set; } = null!;
        public decimal? AreaSize { get; set; }
        public byte? Bedrooms { get; set; }
        public byte? Bathrooms { get; set; }
        public decimal MonthlyRent { get; set; }
        public string UnitStatus { get; set; } = null!;
        public string? Description { get; set; }
    }
}
