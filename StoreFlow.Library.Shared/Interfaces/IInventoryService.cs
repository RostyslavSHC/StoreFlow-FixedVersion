using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/inventory")]
    public interface IInventoryService
    {
        [HttpGet]
        Task<List<InventoryDto>> GetAllAsync();

        [HttpGet("{inventoryId}")]
        Task<InventoryDto?> GetByIdAsync(int inventoryId);

        [HttpPost]
        Task<InventoryDto> CreateAsync(CreateInventoryDto dto);

        [HttpPut("{inventoryId}")]
        Task<InventoryDto> UpdateAsync(int inventoryId, UpdateInventoryDto dto);

        [HttpDelete("{inventoryId}")]
        Task DeleteAsync(int inventoryId);
    }
}
