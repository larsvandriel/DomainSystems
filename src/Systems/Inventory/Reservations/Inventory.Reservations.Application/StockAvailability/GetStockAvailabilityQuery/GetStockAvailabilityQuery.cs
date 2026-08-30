using Common.Messaging.Abstractions.Requests;
using Common.Results;
using Inventory.Reservations.Domain.Models;

namespace Inventory.Reservations.Application.StockAvailability.GetStockAvailabilityQuery
{
    public sealed record GetStockAvailabilityQuery(Guid ItemId) : IRequest<Result<InventoryStockAvailability>>;
}
