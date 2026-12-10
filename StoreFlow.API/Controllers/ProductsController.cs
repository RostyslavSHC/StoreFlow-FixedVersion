using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{productId}")]
        public async Task<ActionResult<ProductDto>> GetById(int productId)
            => Ok(await _service.GetByIdAsync(productId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { productId = created.ProductId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{productId}")]
        public async Task<ActionResult<ProductDto>> Update(int productId, [FromBody] UpdateProductDto dto)
            => Ok(await _service.UpdateAsync(productId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{productId}")]
        public async Task<IActionResult> Delete(int productId)
        {
            await _service.DeleteAsync(productId);
            return NoContent();
        }
    }
}
