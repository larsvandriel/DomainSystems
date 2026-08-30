using Common.Messaging.Abstractions.Requests;
using Common.Results;

namespace Inventory.Reservations.Application.Reservations.ExpireReservation
{
    public sealed record ExpireReservationCommand(Guid ReservationId) : IRequest<Result>;
}
