using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class CouponViewModelMapper
    {
        public static CouponFormViewModel ToFormViewModel(this CouponDto dto)
        {
            return new CouponFormViewModel
            {
                Code = dto.Code,
                Description = dto.Description,
                DiscountType = dto.DiscountType,
                DiscountValue = dto.DiscountValue,
                ProductId = dto.ProductId,
                CategoryId = dto.CategoryId,
                ExpiresAt = dto.ExpiresAt,
                IsActive = dto.IsActive,
                CouponId = dto.CouponId,
            };
        }

        public static CreateCouponDto ToCreateDto(this CouponFormViewModel vm)
        {
            return new CreateCouponDto
            {
                Code = vm.Code,
                Description = vm.Description,
                DiscountType = vm.DiscountType,
                DiscountValue = vm.DiscountValue,
                ProductId = vm.ProductId,
                CategoryId = vm.CategoryId,
                ExpiresAt = vm.ExpiresAt,
                IsActive = vm.IsActive,
            };
        }

        public static UpdateCouponDto ToUpdateDto(this CouponFormViewModel vm)
        {
            return new UpdateCouponDto
            {
                Code = vm.Code,
                Description = vm.Description,
                DiscountType = vm.DiscountType,
                DiscountValue = vm.DiscountValue,
                ProductId = vm.ProductId,
                CategoryId = vm.CategoryId,
                ExpiresAt = vm.ExpiresAt,
                IsActive = vm.IsActive,
                CouponId = vm.CouponId,
            };
        }
    }
}
