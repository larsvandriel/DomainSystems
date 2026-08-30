using Common.Persistence.Concurrency;
using Inventory.Core.Application.Abstractions;
using Inventory.Core.Domain.Models;
using Inventory.Core.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Core.Infrastructure.Persistence.Repositories
{
    public class InventoryStockRepository(InventoryDbContext dbContext) : IInventoryStockRepository
    {
        private readonly InventoryDbContext _dbContext = dbContext;

        public async Task AddAsync(InventoryStock stock, CancellationToken cancellationToken)
        {
            await _dbContext.InventoryStocks.AddAsync(stock.ToEntity(), cancellationToken);
        }

        public async Task UpdateAsync(InventoryStock stock, ConcurrencyToken concurrencyToken, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(stock);
            ArgumentNullException.ThrowIfNull(concurrencyToken);

            var entity = await _dbContext.InventoryStocks.Include(x => x.Item).FirstOrDefaultAsync(x => x.ItemId == stock.Item.Id, cancellationToken)
                ?? throw new InvalidOperationException($"Inventory stock for item '{stock.Item.Id}' was not found.");

            entity.UpdateFromDomain(stock);

            _dbContext.Entry(entity).Property(x => x.RowVersion).OriginalValue = concurrencyToken.ToArray();
        }

        public async Task<ConcurrencySnapshot<InventoryStock>?> GetByItemIdAsync(Guid itemId, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.InventoryStocks
                .AsNoTracking()
                .Include(x => x.Item)
                .FirstOrDefaultAsync(x => x.ItemId == itemId, cancellationToken);

            if (entity == null)
                return null;

            return new ConcurrencySnapshot<InventoryStock>(entity.ToDomain(), new ConcurrencyToken(entity.RowVersion));
        }

        public async Task<IReadOnlyList<InventoryStock>> GetAllAsync(CancellationToken cancellationToken)
        {
            var result = await _dbContext.InventoryStocks
                .AsNoTracking()
                .Include(x => x.Item)
                .ToListAsync(cancellationToken);

            return [.. result.Select(x => x.ToDomain())];
        }
    }
}
