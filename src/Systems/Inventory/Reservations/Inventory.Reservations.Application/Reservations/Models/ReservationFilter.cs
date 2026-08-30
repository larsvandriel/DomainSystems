using Inventory.Reservations.Application.Reservations.Enums;

namespace Inventory.Reservations.Application.Reservations.Models
{
    public sealed record ReservationFilter(
        Guid? ItemId = null,
        string? ItemName = null,
        ReservationSelection Selection = ReservationSelection.All);
}
