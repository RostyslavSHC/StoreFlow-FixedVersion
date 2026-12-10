using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class ShoppingCartMapper
    {
        public static ShoppingCartDto ToDto(this ShoppingCartEntity entity)
        {
            return new ShoppingCartDto
            {
                CustomerId = entity.CustomerId,
                CreatedAt = entity.CreatedAt,
                ShoppingCartId = entity.ShoppingCartId,
                CustomerName = entity.Customer != null ? (entity.Customer.FirstName + " " + entity.Customer.LastName).Trim() : string.Empty,
            };
        }

        public static ShoppingCartEntity ToEntity(this CreateShoppingCartDto dto)
        {
            return new ShoppingCartEntity
            {
                CustomerId = dto.CustomerId,
                CreatedAt = dto.CreatedAt,
            };
        }

        public static void ApplyTo(this UpdateShoppingCartDto dto, ShoppingCartEntity entity)
        {
            entity.CustomerId = dto.CustomerId;
            entity.CreatedAt = dto.CreatedAt;
            entity.ShoppingCartId = dto.ShoppingCartId;
        }
    }
}
