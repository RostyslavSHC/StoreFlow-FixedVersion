using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class ShoppingCartViewModelMapper
    {
        public static ShoppingCartFormViewModel ToFormViewModel(this ShoppingCartDto dto)
        {
            return new ShoppingCartFormViewModel
            {
                CustomerId = dto.CustomerId,
                CreatedAt = dto.CreatedAt,
                ShoppingCartId = dto.ShoppingCartId,
            };
        }

        public static CreateShoppingCartDto ToCreateDto(this ShoppingCartFormViewModel vm)
        {
            return new CreateShoppingCartDto
            {
                CustomerId = vm.CustomerId,
                CreatedAt = vm.CreatedAt,
            };
        }

        public static UpdateShoppingCartDto ToUpdateDto(this ShoppingCartFormViewModel vm)
        {
            return new UpdateShoppingCartDto
            {
                CustomerId = vm.CustomerId,
                CreatedAt = vm.CreatedAt,
                ShoppingCartId = vm.ShoppingCartId,
            };
        }
    }
}
