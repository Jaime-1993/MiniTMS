namespace MiniTMS.Blazor.Models
{
    public class CreateShipmentDto
    {
        public int ClientId { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal WeightKg { get; set; }
        public decimal Value { get; set; }
    }
}