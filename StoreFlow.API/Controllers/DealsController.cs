using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    /* DEALS
     * Only Administrators can create/edit/delete deals.
     * to set only admin tasks use 
     * [Authorize(Roles = "Admin")]
     * Viewing is aunonymous
     */
    [Authorize]
    [ApiController]
    [Route("api/deals")]
    public class DealsController : ControllerBase
    {
        private readonly IDealService _service;

        public DealsController(IDealService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<DealDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{dealId}")]
        public async Task<ActionResult<DealDto>> GetById(int dealId)
            => Ok(await _service.GetByIdAsync(dealId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<DealDto>> Create([FromBody] CreateDealDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { dealId = created.DealId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{dealId}")]
        public async Task<ActionResult<DealDto>> Update(int dealId, [FromBody] UpdateDealDto dto)
            => Ok(await _service.UpdateAsync(dealId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{dealId}")]
        public async Task<IActionResult> Delete(int dealId)
        {
            await _service.DeleteAsync(dealId);
            return NoContent();
        }
    }
}
