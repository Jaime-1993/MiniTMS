using System;

namespace MiniTMS.Api.Models
{
    public class Shipment
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int? CarrierId { get; set; }        // nullable (pode não estar atribuída)
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal WeightKg { get; set; }
        public decimal Value { get; set; }
        public ShipmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }  // nullable

        // Propriedades de navegação:
        // Cada encomenda pertence a um cliente (não nulo)
        public Client Client { get; set; } = null!;
        // Cada encomenda pode ter ou não uma transportadora (nullable)
        public Carrier? Carrier { get; set; }
    }
}