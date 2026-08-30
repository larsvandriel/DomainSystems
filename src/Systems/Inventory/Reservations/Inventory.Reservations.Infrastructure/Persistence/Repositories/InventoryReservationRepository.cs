using Common.Persistence.Concurrency;

using Inventory.Reservations.Application.Abstractions;
using Inventory.Reservations.Domain.Models;
using Inventory.Reservations.Infrastructure.Persistence.Entities;
using Inventory.Reservations.Infrastructure.Persistence.Mappers;

using Microsoft.EntityFrameworkCore;

namespace Inventory.Reservations.Infrastructure.Persistence.Repositories;

public sealed class InventoryReservationRepository(InventoryReservationDbContext dbContext) : IInventoryReservationRepository
{
    private readonly InventoryReservationDbContext _dbContext = dbContext;

    public async Task AddAsync(InventoryReservation reservation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reservation);

        _ = await _dbContext.InventoryReservations.AddAsync(reservation.ToEntity(), cancellationToken);
    }

    public async Task<ConcurrencySnapshot<InventoryReservation>?> GetByIdAsync(Guid reservationId, CancellationToken cancellationToken)
    {
        InventoryReservationEntity? entity = await _dbContext.InventoryReservations.AsNoTracking()
                .Include(x => x.Item)
                .Where(x => x.Id == reservationId)
                .FirstOrDefaultAsync(cancellationToken);

        if (entity == null)
        {
            return null;
        }

        return new ConcurrencySnapshot<InventoryReservation>(entity.ToDomain(), new ConcurrencyToken(entity.RowVersion));
    }

    public async Task<InventoryReservation?> GetByReference(string reference, CancellationToken cancellationToken)
    {
        InventoryReservationEntity? result = await _dbContext.InventoryReservations.AsNoTracking()
                .Include(x => x.Item)
                .Where(x => x.Reference == reference)
                .FirstOrDefaultAsync(cancellationToken);

        return result?.ToDomain();
    }


    public async Task UpdateAsync(InventoryReservation reservation, ConcurrencyToken concurrencyToken, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(reservation);

        InventoryReservationEntity entity = await _dbContext.InventoryReservations.Include(x => x.Item).FirstOrDefaultAsync(x => x.Id == reservation.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Inventory reservation for reservation '{reservation.Id}' was not found.");

        entity.UpdateFromDomain(reservation);

        _dbContext.Entry(entity).Property(x => x.RowVersion).OriginalValue = concurrencyToken.ToArray();
    }
}
