using Common.Messaging.Abstractions.Requests;
using Common.Persistence.Resilience.Execution;
using Common.Results;
using Inventory.Core.Domain.Models;
using Inventory.Reservations.Application.Reservations.Services;

namespace Inventory.Reservations.Application.Reservations.ReserveStock
{
    public sealed class ReserveStockCommandHandler(IResilientTransactionExecutor transactionalExecutor) : IRequestHandler<ReserveStockCommand, Result>
    {
        private readonly IResilientTransactionExecutor _transactionalExecutor = transactionalExecutor;

        public async Task<Result> HandleAsync(ReserveStockCommand request, CancellationToken cancellationToken = default)
        {
            var quantity = Quantity.Create(request.Amount, request.Unit);

            return await _transactionalExecutor.ExecuteAsync<IReservationService>(
                (reservationService, ct) => reservationService.CreateReservationAsync(request.ItemId, quantity, request.Reference, request.ExpiresAt, ct)
                , cancellationToken);
        }
    }
}
