using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderDto>> GetById(int orderId)
            => Ok(await _service.GetByIdAsync(orderId));

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { orderId = created.OrderId }, created);
        }

        [HttpPut("{orderId}")]
        public async Task<ActionResult<OrderDto>> Update(int orderId, [FromBody] UpdateOrderDto dto)
            => Ok(await _service.UpdateAsync(orderId, dto));

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> Delete(int orderId)
        {
            await _service.DeleteAsync(orderId);
            return NoContent();
        }
    }
}
