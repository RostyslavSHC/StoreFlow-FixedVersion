using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{categoryId}")]
        public async Task<ActionResult<CategoryDto>> GetById(int categoryId)
            => Ok(await _service.GetByIdAsync(categoryId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { categoryId = created.CategoryId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{categoryId}")]
        public async Task<ActionResult<CategoryDto>> Update(int categoryId, [FromBody] UpdateCategoryDto dto)
            => Ok(await _service.UpdateAsync(categoryId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{categoryId}")]
        public async Task<IActionResult> Delete(int categoryId)
        {
            await _service.DeleteAsync(categoryId);
            return NoContent();
        }
    }
}
