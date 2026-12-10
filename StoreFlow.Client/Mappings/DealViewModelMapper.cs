using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class DealViewModelMapper
    {
        public static DealFormViewModel ToFormViewModel(this DealDto dto)
        {
            return new DealFormViewModel
            {
                Title = dto.Title,
                Subtitle = dto.Subtitle,
                BadgeText = dto.BadgeText,
                DiscountPercent = dto.DiscountPercent,
                BannerTheme = dto.BannerTheme,
                IsSeasonal = dto.IsSeasonal,
                ShowOnHome = dto.ShowOnHome,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
                ProductId = dto.ProductId,
                DealId = dto.DealId,
            };
        }

        public static CreateDealDto ToCreateDto(this DealFormViewModel vm)
        {
            return new CreateDealDto
            {
                Title = vm.Title,
                Subtitle = vm.Subtitle,
                BadgeText = vm.BadgeText,
                DiscountPercent = vm.DiscountPercent,
                BannerTheme = vm.BannerTheme,
                IsSeasonal = vm.IsSeasonal,
                ShowOnHome = vm.ShowOnHome,
                DisplayOrder = vm.DisplayOrder,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
                ProductId = vm.ProductId,
            };
        }

        public static UpdateDealDto ToUpdateDto(this DealFormViewModel vm)
        {
            return new UpdateDealDto
            {
                Title = vm.Title,
                Subtitle = vm.Subtitle,
                BadgeText = vm.BadgeText,
                DiscountPercent = vm.DiscountPercent,
                BannerTheme = vm.BannerTheme,
                IsSeasonal = vm.IsSeasonal,
                ShowOnHome = vm.ShowOnHome,
                DisplayOrder = vm.DisplayOrder,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
                ProductId = vm.ProductId,
                DealId = vm.DealId,
            };
        }
    }
}
