using Common.Persistence.Concurrency;
using Inventory.Reservations.Domain.Models;

namespace Inventory.Reservations.Application.Abstractions
{
    public interface IInventoryReservationRepository
    {
        Task AddAsync(InventoryReservation reservation, CancellationToken cancellationToken);
        Task<InventoryReservation?> GetByReference(string reference, CancellationToken cancellationToken);
        Task<ConcurrencySnapshot<InventoryReservation>?> GetByIdAsync(Guid reservationId, CancellationToken cancellationToken);
        Task UpdateAsync(InventoryReservation reservation, ConcurrencyToken concurrencyToken, CancellationToken cancellationToken);
    }
}
