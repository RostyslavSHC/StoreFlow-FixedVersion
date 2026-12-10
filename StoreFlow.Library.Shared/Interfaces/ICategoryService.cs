using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/categories")]
    public interface ICategoryService
    {
        [HttpGet]
        Task<List<CategoryDto>> GetAllAsync();

        [HttpGet("{categoryId}")]
        Task<CategoryDto?> GetByIdAsync(int categoryId);

        [HttpPost]
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);

        [HttpPut("{categoryId}")]
        Task<CategoryDto> UpdateAsync(int categoryId, UpdateCategoryDto dto);

        [HttpDelete("{categoryId}")]
        Task DeleteAsync(int categoryId);
    }
}
