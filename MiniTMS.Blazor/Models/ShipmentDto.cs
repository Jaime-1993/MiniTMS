namespace MiniTMS.Blazor.Models
{
    public class ShipmentDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public int? CarrierId { get; set; }
        public string? CarrierName { get; set; }
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal WeightKg { get; set; }
        public decimal Value { get; set; }
        public string Status { get; set; } = string.Empty; // "Pending", "InTransit", "Delivered"
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }
}