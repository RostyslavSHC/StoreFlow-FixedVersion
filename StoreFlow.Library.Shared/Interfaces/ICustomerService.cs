using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/customers")]
    public interface ICustomerService
    {
        [HttpGet]
        Task<List<CustomerDto>> GetAllAsync();

        [HttpGet("{customerId}")]
        Task<CustomerDto?> GetByIdAsync(int customerId);

        [HttpPost]
        Task<CustomerDto> CreateAsync(CreateCustomerDto dto);

        [HttpPut("{customerId}")]
        Task<CustomerDto> UpdateAsync(int customerId, UpdateCustomerDto dto);

        [HttpDelete("{customerId}")]
        Task DeleteAsync(int customerId);
    }
}
