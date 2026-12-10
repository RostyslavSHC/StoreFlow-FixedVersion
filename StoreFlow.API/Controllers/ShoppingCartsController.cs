using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/shoppingcarts")]
    public class ShoppingCartsController : ControllerBase
    {
        private readonly IShoppingCartService _service;

        public ShoppingCartsController(IShoppingCartService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShoppingCartDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{shoppingCartId}")]
        public async Task<ActionResult<ShoppingCartDto>> GetById(int shoppingCartId)
            => Ok(await _service.GetByIdAsync(shoppingCartId));

        [HttpPost]
        public async Task<ActionResult<ShoppingCartDto>> Create([FromBody] CreateShoppingCartDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { shoppingCartId = created.ShoppingCartId }, created);
        }

        [HttpPut("{shoppingCartId}")]
        public async Task<ActionResult<ShoppingCartDto>> Update(int shoppingCartId, [FromBody] UpdateShoppingCartDto dto)
            => Ok(await _service.UpdateAsync(shoppingCartId, dto));

        [HttpDelete("{shoppingCartId}")]
        public async Task<IActionResult> Delete(int shoppingCartId)
        {
            await _service.DeleteAsync(shoppingCartId);
            return NoContent();
        }
    }
}
