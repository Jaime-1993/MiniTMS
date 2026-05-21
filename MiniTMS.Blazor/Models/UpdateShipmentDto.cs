namespace MiniTMS.Blazor.Models
{
    public class UpdateShipmentDto
    {
        public string Status { get; set; } = string.Empty;
        public int? CarrierId { get; set; }
    }
}