using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/products")]
    public interface IProductService
    {
        [HttpGet]
        Task<List<ProductDto>> GetAllAsync();

        [HttpGet("{productId}")]
        Task<ProductDto?> GetByIdAsync(int productId);

        [HttpPost]
        Task<ProductDto> CreateAsync(CreateProductDto dto);

        [HttpPut("{productId}")]
        Task<ProductDto> UpdateAsync(int productId, UpdateProductDto dto);

        [HttpDelete("{productId}")]
        Task DeleteAsync(int productId);
    }
}
