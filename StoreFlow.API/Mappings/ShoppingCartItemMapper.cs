using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class ShoppingCartItemMapper
    {
        public static ShoppingCartItemDto ToDto(this ShoppingCartItemEntity entity)
        {
            return new ShoppingCartItemDto
            {
                ShoppingCartId = entity.ShoppingCartId,
                ProductId = entity.ProductId,
                Quantity = entity.Quantity,
                UnitPrice = entity.UnitPrice,
                CouponCode = entity.CouponCode,
                DiscountAmount = entity.DiscountAmount,
                ShoppingCartItemId = entity.ShoppingCartItemId,
                ProductName = entity.Product != null ? entity.Product.Name : string.Empty,
                LineTotal = (entity.Quantity * entity.UnitPrice) - entity.DiscountAmount,
            };
        }

        public static ShoppingCartItemEntity ToEntity(this CreateShoppingCartItemDto dto)
        {
            return new ShoppingCartItemEntity
            {
                ShoppingCartId = dto.ShoppingCartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                CouponCode = dto.CouponCode,
                DiscountAmount = dto.DiscountAmount,
            };
        }

        public static void ApplyTo(this UpdateShoppingCartItemDto dto, ShoppingCartItemEntity entity)
        {
            entity.ShoppingCartId = dto.ShoppingCartId;
            entity.ProductId = dto.ProductId;
            entity.Quantity = dto.Quantity;
            entity.UnitPrice = dto.UnitPrice;
            entity.CouponCode = dto.CouponCode;
            entity.DiscountAmount = dto.DiscountAmount;
            entity.ShoppingCartItemId = dto.ShoppingCartItemId;
        }
    }
}
