using MiniTMS.Api.Models;
using MiniTMS.Api.Data;

namespace MiniTMS.Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Garante que a base de dados existe e as tabelas estão criadas
            context.Database.EnsureCreated();

            // Se já existirem clientes, assume que a BD já tem dados e sai
            if (context.Clients.Any())
            {
                return; // Já foi semeada
            }

            // 1. Adicionar clientes de exemplo
            var clients = new Client[]
            {
                new Client { Name = "Logística Silva", Email = "contato@logisticasilva.com", Phone = "912345678", Address = "Rua A, 100, Lisboa" },
                new Client { Name = "Transportes Ferreira", Email = "geral@transportesferreira.pt", Phone = "923456789", Address = "Av. B, 200, Porto" },
                new Client { Name = "Distribuição Rápida", Email = "info@distribuicaorapida.pt", Phone = "934567890", Address = "Rua C, 300, Coimbra" }
            };
            context.Clients.AddRange(clients);
            context.SaveChanges();

            // 2. Adicionar transportadoras de exemplo
            var carriers = new Carrier[]
            {
                new Carrier { Name = "DHL", VehiclePlate = "12-AB-34", MaxWeightKg = 1000 },
                new Carrier { Name = "UPS", VehiclePlate = "56-CD-78", MaxWeightKg = 800 },
                new Carrier { Name = "CTT Expresso", VehiclePlate = "90-EF-12", MaxWeightKg = 500 }
            };
            context.Carriers.AddRange(carriers);
            context.SaveChanges();

            // 3. Adicionar encomendas de exemplo
            // Precisamos dos IDs dos clientes e transportadoras já guardados
            var client1 = context.Clients.First(c => c.Name == "Logística Silva");
            var client2 = context.Clients.First(c => c.Name == "Transportes Ferreira");
            var carrier1 = context.Carriers.First(c => c.Name == "DHL");
            var carrier2 = context.Carriers.First(c => c.Name == "UPS");

            var shipments = new Shipment[]
            {
                new Shipment
                {
                    ClientId = client1.Id,
                    CarrierId = carrier1.Id,
                    Origin = "Lisboa",
                    Destination = "Porto",
                    WeightKg = 150,
                    Value = 1250.50m,
                    Status = ShipmentStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    DeliveredAt = null
                },
                new Shipment
                {
                    ClientId = client1.Id,
                    CarrierId = carrier2.Id,
                    Origin = "Porto",
                    Destination = "Faro",
                    WeightKg = 80,
                    Value = 320.00m,
                    Status = ShipmentStatus.InTransit,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    DeliveredAt = null
                },
                new Shipment
                {
                    ClientId = client2.Id,
                    CarrierId = carrier1.Id,
                    Origin = "Coimbra",
                    Destination = "Lisboa",
                    WeightKg = 200,
                    Value = 780.30m,
                    Status = ShipmentStatus.Delivered,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    DeliveredAt = DateTime.UtcNow.AddDays(-2)
                },
                new Shipment
                {
                    ClientId = client2.Id,
                    CarrierId = null,
                    Origin = "Braga",
                    Destination = "Porto",
                    WeightKg = 45,
                    Value = 99.99m,
                    Status = ShipmentStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    DeliveredAt = null
                }
            };
            context.Shipments.AddRange(shipments);
            context.SaveChanges();
        }
    }
}