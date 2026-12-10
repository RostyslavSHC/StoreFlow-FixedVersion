using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/orders")]
    public interface IOrderService
    {
        [HttpGet]
        Task<List<OrderDto>> GetAllAsync();

        [HttpGet("{orderId}")]
        Task<OrderDto?> GetByIdAsync(int orderId);

        [HttpPost]
        Task<OrderDto> CreateAsync(CreateOrderDto dto);

        [HttpPut("{orderId}")]
        Task<OrderDto> UpdateAsync(int orderId, UpdateOrderDto dto);

        [HttpDelete("{orderId}")]
        Task DeleteAsync(int orderId);
    }
}
