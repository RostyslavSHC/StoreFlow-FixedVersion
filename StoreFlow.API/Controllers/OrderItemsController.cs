using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/orderitems")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemService _service;

        public OrderItemsController(IOrderItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderItemDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{orderItemId}")]
        public async Task<ActionResult<OrderItemDto>> GetById(int orderItemId)
            => Ok(await _service.GetByIdAsync(orderItemId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<OrderItemDto>> Create([FromBody] CreateOrderItemDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { orderItemId = created.OrderItemId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{orderItemId}")]
        public async Task<ActionResult<OrderItemDto>> Update(int orderItemId, [FromBody] UpdateOrderItemDto dto)
            => Ok(await _service.UpdateAsync(orderItemId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{orderItemId}")]
        public async Task<IActionResult> Delete(int orderItemId)
        {
            await _service.DeleteAsync(orderItemId);
            return NoContent();
        }
    }
}
