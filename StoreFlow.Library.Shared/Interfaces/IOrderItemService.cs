using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/orderitems")]
    public interface IOrderItemService
    {
        [HttpGet]
        Task<List<OrderItemDto>> GetAllAsync();

        [HttpGet("{orderItemId}")]
        Task<OrderItemDto?> GetByIdAsync(int orderItemId);

        [HttpPost]
        Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto);

        [HttpPut("{orderItemId}")]
        Task<OrderItemDto> UpdateAsync(int orderItemId, UpdateOrderItemDto dto);

        [HttpDelete("{orderItemId}")]
        Task DeleteAsync(int orderItemId);
    }
}
