using Inventory.Reservations.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Reservations.Infrastructure
{
    public sealed class InventoryReservationDbContext(DbContextOptions<InventoryReservationDbContext> options) : DbContext(options)
    {
        public DbSet<InventoryReservationCapacityEntity> InventoryReservationCapacities => Set<InventoryReservationCapacityEntity>();
        public DbSet<InventoryReservationEntity> InventoryReservations => Set<InventoryReservationEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryReservationDbContext).Assembly);
        }
    }
}
