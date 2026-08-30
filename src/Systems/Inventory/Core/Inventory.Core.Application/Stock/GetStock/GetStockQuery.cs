using Common.Messaging.Abstractions.Requests;
using Common.Results;
using Inventory.Core.Domain.Models;

namespace Inventory.Core.Application.Stock.GetStock
{
    public sealed record GetStockQuery : IRequest<Result<InventoryStock>>
    {
        public required Guid ItemId { get; init; }
    }
}
