using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    [ApiRoute("api/deals")]
    public interface IDealService
    {
        [HttpGet]
        Task<List<DealDto>> GetAllAsync();

        [HttpGet("{dealId}")]
        Task<DealDto?> GetByIdAsync(int dealId);

        [HttpPost]
        Task<DealDto> CreateAsync(CreateDealDto dto);

        [HttpPut("{dealId}")]
        Task<DealDto> UpdateAsync(int dealId, UpdateDealDto dto);

        [HttpDelete("{dealId}")]
        Task DeleteAsync(int dealId);
    }
}
