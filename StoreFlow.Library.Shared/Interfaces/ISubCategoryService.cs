using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/subcategories")]
    public interface ISubCategoryService
    {
        [HttpGet]
        Task<List<SubCategoryDto>> GetAllAsync();

        [HttpGet("{subCategoryId}")]
        Task<SubCategoryDto?> GetByIdAsync(int subCategoryId);

        [HttpPost]
        Task<SubCategoryDto> CreateAsync(CreateSubCategoryDto dto);

        [HttpPut("{subCategoryId}")]
        Task<SubCategoryDto> UpdateAsync(int subCategoryId, UpdateSubCategoryDto dto);

        [HttpDelete("{subCategoryId}")]
        Task DeleteAsync(int subCategoryId);
    }
}
