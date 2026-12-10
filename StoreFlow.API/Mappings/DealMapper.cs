using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class DealMapper
    {
        public static DealDto ToDto(this DealEntity entity)
        {
            return new DealDto
            {
                Title = entity.Title,
                Subtitle = entity.Subtitle,
                BadgeText = entity.BadgeText,
                DiscountPercent = entity.DiscountPercent,
                BannerTheme = entity.BannerTheme,
                IsSeasonal = entity.IsSeasonal,
                ShowOnHome = entity.ShowOnHome,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive,
                CategoryId = entity.CategoryId,
                ProductId = entity.ProductId,
                DealId = entity.DealId,
                CategoryName = entity.Category != null ? entity.Category.Name : string.Empty,
                ProductName = entity.Product != null ? entity.Product.Name : string.Empty,
            };
        }

        public static DealEntity ToEntity(this CreateDealDto dto)
        {
            return new DealEntity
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
            };
        }

        public static void ApplyTo(this UpdateDealDto dto, DealEntity entity)
        {
            entity.Title = dto.Title;
            entity.Subtitle = dto.Subtitle;
            entity.BadgeText = dto.BadgeText;
            entity.DiscountPercent = dto.DiscountPercent;
            entity.BannerTheme = dto.BannerTheme;
            entity.IsSeasonal = dto.IsSeasonal;
            entity.ShowOnHome = dto.ShowOnHome;
            entity.DisplayOrder = dto.DisplayOrder;
            entity.IsActive = dto.IsActive;
            entity.CategoryId = dto.CategoryId;
            entity.ProductId = dto.ProductId;
            entity.DealId = dto.DealId;
        }
    }
}
