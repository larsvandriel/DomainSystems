using Common.Messaging.Abstractions.Requests;
using Common.Results;

namespace Inventory.Reservations.Application.Reservations.CommitReservation
{
    public sealed record CommitReservationCommand(Guid ReservationId) : IRequest<Result>;
}
