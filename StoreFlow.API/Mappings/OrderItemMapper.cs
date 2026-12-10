using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class OrderItemMapper
    {
        public static OrderItemDto ToDto(this OrderItemEntity entity)
        {
            return new OrderItemDto
            {
                OrderId = entity.OrderId,
                ProductId = entity.ProductId,
                Quantity = entity.Quantity,
                UnitPrice = entity.UnitPrice,
                CouponCode = entity.CouponCode,
                DiscountAmount = entity.DiscountAmount,
                OrderItemId = entity.OrderItemId,
                ProductName = entity.Product != null ? entity.Product.Name : string.Empty,
                LineTotal = (entity.Quantity * entity.UnitPrice) - entity.DiscountAmount,
            };
        }

        public static OrderItemEntity ToEntity(this CreateOrderItemDto dto)
        {
            return new OrderItemEntity
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                CouponCode = dto.CouponCode,
                DiscountAmount = dto.DiscountAmount,
            };
        }

        public static void ApplyTo(this UpdateOrderItemDto dto, OrderItemEntity entity)
        {
            entity.OrderId = dto.OrderId;
            entity.ProductId = dto.ProductId;
            entity.Quantity = dto.Quantity;
            entity.UnitPrice = dto.UnitPrice;
            entity.CouponCode = dto.CouponCode;
            entity.DiscountAmount = dto.DiscountAmount;
            entity.OrderItemId = dto.OrderItemId;
        }
    }
}
