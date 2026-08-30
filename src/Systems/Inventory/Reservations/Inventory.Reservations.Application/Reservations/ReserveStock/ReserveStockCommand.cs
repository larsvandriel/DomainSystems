using Common.Messaging.Abstractions.Requests;
using Common.Results;

namespace Inventory.Reservations.Application.Reservations.ReserveStock
{
    public sealed record ReserveStockCommand(
        Guid ItemId,
        decimal Amount,
        string Unit,
        string? Reference,
        DateTimeOffset? ExpiresAt) : IRequest<Result>;
}
