using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class ShoppingCartItemViewModelMapper
    {
        public static ShoppingCartItemFormViewModel ToFormViewModel(this ShoppingCartItemDto dto)
        {
            return new ShoppingCartItemFormViewModel
            {
                ShoppingCartId = dto.ShoppingCartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                CouponCode = dto.CouponCode,
                DiscountAmount = dto.DiscountAmount,
                ShoppingCartItemId = dto.ShoppingCartItemId,
            };
        }

        public static CreateShoppingCartItemDto ToCreateDto(this ShoppingCartItemFormViewModel vm)
        {
            return new CreateShoppingCartItemDto
            {
                ShoppingCartId = vm.ShoppingCartId,
                ProductId = vm.ProductId,
                Quantity = vm.Quantity,
                UnitPrice = vm.UnitPrice,
                CouponCode = vm.CouponCode,
                DiscountAmount = vm.DiscountAmount,
            };
        }

        public static UpdateShoppingCartItemDto ToUpdateDto(this ShoppingCartItemFormViewModel vm)
        {
            return new UpdateShoppingCartItemDto
            {
                ShoppingCartId = vm.ShoppingCartId,
                ProductId = vm.ProductId,
                Quantity = vm.Quantity,
                UnitPrice = vm.UnitPrice,
                CouponCode = vm.CouponCode,
                DiscountAmount = vm.DiscountAmount,
                ShoppingCartItemId = vm.ShoppingCartItemId,
            };
        }
    }
}
