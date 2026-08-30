using Common.Messaging.Abstractions.Requests;
using Common.Results;
using Inventory.Core.Domain.Models;

namespace Inventory.Core.Application.Stock.GetStockHistory
{
    public sealed record GetStockHistoryQuery : IRequest<Result<IReadOnlyList<InventoryMutation>>>
    {
        public required Guid ItemId { get; init; }
    }
}
