using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    /* INVENTORY
     * ADMIN ONLY
     */
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<InventoryDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{inventoryId}")]
        public async Task<ActionResult<InventoryDto>> GetById(int inventoryId)
            => Ok(await _service.GetByIdAsync(inventoryId));

        [HttpPost]
        public async Task<ActionResult<InventoryDto>> Create([FromBody] CreateInventoryDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { inventoryId = created.InventoryId }, created);
        }

        [HttpPut("{inventoryId}")]
        public async Task<ActionResult<InventoryDto>> Update(int inventoryId, [FromBody] UpdateInventoryDto dto)
            => Ok(await _service.UpdateAsync(inventoryId, dto));

        [HttpDelete("{inventoryId}")]
        public async Task<IActionResult> Delete(int inventoryId)
        {
            await _service.DeleteAsync(inventoryId);
            return NoContent();
        }
    }
}
