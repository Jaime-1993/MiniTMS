namespace MiniTMS.Api.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }  // nullable, pode ser nulo na BD

        // Propriedade de navegação: um cliente tem muitas encomendas
        public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}