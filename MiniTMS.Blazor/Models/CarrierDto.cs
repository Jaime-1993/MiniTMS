namespace MiniTMS.Blazor.Models
{
    public class CarrierDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string VehiclePlate { get; set; } = string.Empty;
        public decimal MaxWeightKg { get; set; }
    }
}