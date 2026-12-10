using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    /* COUPONS
     * Only Administrators can create/edit/delete coupons.
     * to set only admin tasks use 
     * [Authorize(Roles = "Admin")]
     * Viewing is aunonymous
     */
    [Authorize]
    [ApiController]
    [Route("api/coupons")]
    public class CouponsController : ControllerBase
    {
        private readonly ICouponService _service;

        public CouponsController(ICouponService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<CouponDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{couponId}")]
        public async Task<ActionResult<CouponDto>> GetById(int couponId)
            => Ok(await _service.GetByIdAsync(couponId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CouponDto>> Create([FromBody] CreateCouponDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { couponId = created.CouponId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{couponId}")]
        public async Task<ActionResult<CouponDto>> Update(int couponId, [FromBody] UpdateCouponDto dto)
            => Ok(await _service.UpdateAsync(couponId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{couponId}")]
        public async Task<IActionResult> Delete(int couponId)
        {
            await _service.DeleteAsync(couponId);
            return NoContent();
        }
    }
}
