using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/subcategories")]
    public class SubCategoriesController : ControllerBase
    {
        private readonly ISubCategoryService _service;

        public SubCategoriesController(ISubCategoryService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<SubCategoryDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [AllowAnonymous]
        [HttpGet("{subCategoryId}")]
        public async Task<ActionResult<SubCategoryDto>> GetById(int subCategoryId)
            => Ok(await _service.GetByIdAsync(subCategoryId));

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<SubCategoryDto>> Create([FromBody] CreateSubCategoryDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { subCategoryId = created.SubCategoryId }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{subCategoryId}")]
        public async Task<ActionResult<SubCategoryDto>> Update(int subCategoryId, [FromBody] UpdateSubCategoryDto dto)
            => Ok(await _service.UpdateAsync(subCategoryId, dto));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{subCategoryId}")]
        public async Task<IActionResult> Delete(int subCategoryId)
        {
            await _service.DeleteAsync(subCategoryId);
            return NoContent();
        }
    }
}
