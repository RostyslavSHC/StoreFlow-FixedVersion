using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class CouponMapper
    {
        public static CouponDto ToDto(this CouponEntity entity)
        {
            return new CouponDto
            {
                Code = entity.Code,
                Description = entity.Description,
                DiscountType = entity.DiscountType,
                DiscountValue = entity.DiscountValue,
                ProductId = entity.ProductId,
                CategoryId = entity.CategoryId,
                ExpiresAt = entity.ExpiresAt,
                IsActive = entity.IsActive,
                CouponId = entity.CouponId,
                ProductName = entity.Product != null ? entity.Product.Name : string.Empty,
                CategoryName = entity.Category != null ? entity.Category.Name : string.Empty,
            };
        }

        public static CouponEntity ToEntity(this CreateCouponDto dto)
        {
            return new CouponEntity
            {
                Code = dto.Code,
                Description = dto.Description,
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                ProductId = dto.ProductId,
                CategoryId = dto.CategoryId,
                ExpiresAt = dto.ExpiresAt,
                IsActive = dto.IsActive,
            };
        }

        public static void ApplyTo(this UpdateCouponDto dto, CouponEntity entity)
        {
            entity.Code = dto.Code;
            entity.Description = dto.Description;
            entity.DiscountType = dto.DiscountType;
            entity.DiscountValue = dto.DiscountValue;
            entity.ProductId = dto.ProductId;
            entity.CategoryId = dto.CategoryId;
            entity.ExpiresAt = dto.ExpiresAt;
            entity.IsActive = dto.IsActive;
            entity.CouponId = dto.CouponId;
        }
    }
}
