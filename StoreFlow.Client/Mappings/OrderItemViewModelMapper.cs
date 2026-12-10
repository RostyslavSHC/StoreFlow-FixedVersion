using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class OrderItemViewModelMapper
    {
        public static OrderItemFormViewModel ToFormViewModel(this OrderItemDto dto)
        {
            return new OrderItemFormViewModel
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                CouponCode = dto.CouponCode,
                DiscountAmount = dto.DiscountAmount,
                OrderItemId = dto.OrderItemId,
            };
        }

        public static CreateOrderItemDto ToCreateDto(this OrderItemFormViewModel vm)
        {
            return new CreateOrderItemDto
            {
                OrderId = vm.OrderId,
                ProductId = vm.ProductId,
                Quantity = vm.Quantity,
                UnitPrice = vm.UnitPrice,
                CouponCode = vm.CouponCode,
                DiscountAmount = vm.DiscountAmount,
            };
        }

        public static UpdateOrderItemDto ToUpdateDto(this OrderItemFormViewModel vm)
        {
            return new UpdateOrderItemDto
            {
                OrderId = vm.OrderId,
                ProductId = vm.ProductId,
                Quantity = vm.Quantity,
                UnitPrice = vm.UnitPrice,
                CouponCode = vm.CouponCode,
                DiscountAmount = vm.DiscountAmount,
                OrderItemId = vm.OrderItemId,
            };
        }
    }
}
