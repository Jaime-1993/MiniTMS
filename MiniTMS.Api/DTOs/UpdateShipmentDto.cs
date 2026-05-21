namespace MiniTMS.Api.DTOs
{
    public class UpdateShipmentDto
    {
        public string Status { get; set; } = string.Empty; // "Pending", "InTransit", "Delivered"
        public int? CarrierId { get; set; } // opcional
    }
}