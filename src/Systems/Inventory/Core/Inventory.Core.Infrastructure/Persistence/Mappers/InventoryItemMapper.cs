using Inventory.Core.Domain.Models;
using Inventory.Core.Infrastructure.Persistence.Entities;

namespace Inventory.Core.Infrastructure.Persistence.Mappers
{
    public static class InventoryItemMapper
    {
        public static InventoryItem ToDomain(this InventoryItemEntity entity)
        {
            return InventoryItem.Create(entity.Id, entity.Name);
        }

        public static InventoryItemEntity ToEntity(this InventoryItem item)
        {
            return new InventoryItemEntity
            {
                Id = item.Id,
                Name = item.Name,
            };
        }
    }
}
