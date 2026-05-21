using Microsoft.EntityFrameworkCore;
using MiniTMS.Api.Models;

namespace MiniTMS.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets – cada um representa uma tabela na BD
        public DbSet<Client> Clients { get; set; }
        public DbSet<Carrier> Carriers { get; set; }
        public DbSet<Shipment> Shipments { get; set; }

        // Configuração adicional de relacionamentos (fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamento 1:N entre Client e Shipment
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.Client)
                .WithMany(c => c.Shipments)
                .HasForeignKey(s => s.ClientId)
                .OnDelete(DeleteBehavior.Cascade); // se apagar cliente, apaga encomendas

            // Relacionamento 1:N entre Carrier e Shipment
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.Carrier)
                .WithMany(c => c.Shipments)
                .HasForeignKey(s => s.CarrierId)
                .OnDelete(DeleteBehavior.SetNull); // se apagar transportadora, CarrierId fica nulo
        }
    }
}