namespace MiniTMS.Api.DTOs
{
    public class CreateCarrierDto
    {
        public string Name { get; set; } = string.Empty;
        public string VehiclePlate { get; set; } = string.Empty;
        public decimal MaxWeightKg { get; set; }
    }
}