using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    /* view coupons */
    [ApiRoute("api/coupons")]
    public interface ICouponService
    {
        [HttpGet]
        Task<List<CouponDto>> GetAllAsync();

        [HttpGet("{couponId}")]
        Task<CouponDto?> GetByIdAsync(int couponId);

        [HttpPost]
        Task<CouponDto> CreateAsync(CreateCouponDto dto);

        [HttpPut("{couponId}")]
        Task<CouponDto> UpdateAsync(int couponId, UpdateCouponDto dto);

        [HttpDelete("{couponId}")]
        Task DeleteAsync(int couponId);
    }
}
