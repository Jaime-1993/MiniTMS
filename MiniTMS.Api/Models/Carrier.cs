namespace MiniTMS.Api.Models
{
    public class Carrier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string VehiclePlate { get; set; } = string.Empty;
        public decimal MaxWeightKg { get; set; }

        // Propriedade de navegação: uma transportadora tem muitas encomendas
        public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    }
}