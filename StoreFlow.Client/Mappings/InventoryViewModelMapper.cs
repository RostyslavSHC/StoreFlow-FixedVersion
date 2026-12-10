using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class InventoryViewModelMapper
    {
        public static InventoryFormViewModel ToFormViewModel(this InventoryDto dto)
        {
            return new InventoryFormViewModel
            {
                ProductId = dto.ProductId,
                OnHand = dto.OnHand,
                OnHold = dto.OnHold,
                ReorderLevel = dto.ReorderLevel,
                LastUpdated = dto.LastUpdated,
                InventoryId = dto.InventoryId,
            };
        }

        public static CreateInventoryDto ToCreateDto(this InventoryFormViewModel vm)
        {
            return new CreateInventoryDto
            {
                ProductId = vm.ProductId,
                OnHand = vm.OnHand,
                OnHold = vm.OnHold,
                ReorderLevel = vm.ReorderLevel,
                LastUpdated = vm.LastUpdated,
            };
        }

        public static UpdateInventoryDto ToUpdateDto(this InventoryFormViewModel vm)
        {
            return new UpdateInventoryDto
            {
                ProductId = vm.ProductId,
                OnHand = vm.OnHand,
                OnHold = vm.OnHold,
                ReorderLevel = vm.ReorderLevel,
                LastUpdated = vm.LastUpdated,
                InventoryId = vm.InventoryId,
            };
        }
    }
}
