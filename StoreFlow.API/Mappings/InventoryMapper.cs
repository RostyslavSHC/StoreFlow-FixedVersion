using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class InventoryMapper
    {
        public static InventoryDto ToDto(this InventoryEntity entity)
        {
            return new InventoryDto
            {
                ProductId = entity.ProductId,
                OnHand = entity.OnHand,
                OnHold = entity.OnHold,
                ReorderLevel = entity.ReorderLevel,
                LastUpdated = entity.LastUpdated,
                InventoryId = entity.InventoryId,
                ProductName = entity.Product != null ? entity.Product.Name : string.Empty,
                Available = entity.OnHand - entity.OnHold,
            };
        }

        public static InventoryEntity ToEntity(this CreateInventoryDto dto)
        {
            return new InventoryEntity
            {
                ProductId = dto.ProductId,
                OnHand = dto.OnHand,
                OnHold = dto.OnHold,
                ReorderLevel = dto.ReorderLevel,
                LastUpdated = dto.LastUpdated,
            };
        }

        public static void ApplyTo(this UpdateInventoryDto dto, InventoryEntity entity)
        {
            entity.ProductId = dto.ProductId;
            entity.OnHand = dto.OnHand;
            entity.OnHold = dto.OnHold;
            entity.ReorderLevel = dto.ReorderLevel;
            entity.LastUpdated = dto.LastUpdated;
            entity.InventoryId = dto.InventoryId;
        }
    }
}
