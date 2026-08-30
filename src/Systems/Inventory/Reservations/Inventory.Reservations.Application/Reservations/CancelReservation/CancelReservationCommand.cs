using Common.Messaging.Abstractions.Requests;
using Common.Results;

namespace Inventory.Reservations.Application.Reservations.CancelReservation
{
    public sealed record CancelReservationCommand(Guid ReservationId) : IRequest<Result>;
}
