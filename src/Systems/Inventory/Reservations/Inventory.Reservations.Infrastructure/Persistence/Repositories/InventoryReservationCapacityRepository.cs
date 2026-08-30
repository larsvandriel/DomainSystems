using Common.Persistence.Concurrency;

using Inventory.Core.Infrastructure.Persistence.Mappers;
using Inventory.Reservations.Application.Abstractions;
using Inventory.Reservations.Domain.Models;
using Inventory.Reservations.Infrastructure.Persistence.Entities;
using Inventory.Reservations.Infrastructure.Persistence.Mappers;

using Microsoft.EntityFrameworkCore;

namespace Inventory.Reservations.Infrastructure.Persistence.Repositories;

public sealed class InventoryReservationCapacityRepository(InventoryReservationDbContext dbContext) : IInventoryReservationCapacityRepository
{
    public async Task AddAsync(InventoryReservationCapacity capacity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(capacity);

        _ = await dbContext.InventoryReservationCapacities.AddAsync(capacity.ToEntity(), cancellationToken);
    }

    public async Task<IReadOnlyList<InventoryReservationCapacity>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<InventoryReservationCapacityEntity> entities = await dbContext.InventoryReservationCapacities
                .AsNoTracking()
                .Include(x => x.Item)
                .ToListAsync(cancellationToken);

        return [.. entities.Select(x => x.ToDomain())];
    }

    public async Task<ConcurrencySnapshot<InventoryReservationCapacity>?> GetByItemIdAsync(Guid itemId, CancellationToken cancellationToken)
    {
        InventoryReservationCapacityEntity? entity = await dbContext.InventoryReservationCapacities
                .AsNoTracking()
                .Include(x => x.Item)
                .FirstOrDefaultAsync(x => x.ItemId == itemId, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        return new ConcurrencySnapshot<InventoryReservationCapacity>(entity.ToDomain(), new ConcurrencyToken(entity.RowVersion));
    }

    public async Task UpdateAsync(InventoryReservationCapacity capacity, ConcurrencyToken concurrencyToken, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(capacity);
        ArgumentNullException.ThrowIfNull(concurrencyToken);

        InventoryReservationCapacityEntity entity = await dbContext.InventoryReservationCapacities.FirstOrDefaultAsync(x => x.ItemId == capacity.Item.Id, cancellationToken) ?? throw new InvalidOperationException($"Reservation capacity for item '{capacity.Item.Id}' was not found.");

        entity.UpdateFromDomain(capacity);

        dbContext.Entry(entity).Property(x => x.RowVersion).OriginalValue = concurrencyToken.ToArray();
    }
}
