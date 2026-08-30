using Common.Messaging.Abstractions.Requests;
using Common.Results;

namespace Inventory.Core.Application.Stock.IncreaseStock
{
    public sealed record IncreaseStockCommand(Guid ItemId, string ItemName, decimal Amount, string Unit) : IRequest<Result>;
}
