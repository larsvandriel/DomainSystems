using Common.Messaging.Abstractions.Requests;
using Common.Results;
using Inventory.Reservations.Domain.Models;

namespace Inventory.Reservations.Application.StockAvailability.GetCurrentStockAvailabilityQuery
{
    public sealed record GetCurrentStockAvailabilityQuery : IRequest<Result<IReadOnlyList<InventoryStockAvailability>>>;
}
