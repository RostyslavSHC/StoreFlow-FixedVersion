using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    /* need to individually manage shopping cart items
     * and any business logic applied to them (coupons, deals, quantity) */
    [ApiRoute("api/shoppingcartitems")]
    public interface IShoppingCartItemService
    {
        [HttpGet]
        Task<List<ShoppingCartItemDto>> GetAllAsync();

        [HttpGet("{shoppingCartItemId}")]
        Task<ShoppingCartItemDto?> GetByIdAsync(int shoppingCartItemId);

        [HttpPost]
        Task<ShoppingCartItemDto> CreateAsync(CreateShoppingCartItemDto dto);

        [HttpPut("{shoppingCartItemId}")]
        Task<ShoppingCartItemDto> UpdateAsync(int shoppingCartItemId, UpdateShoppingCartItemDto dto);

        [HttpDelete("{shoppingCartItemId}")]
        Task DeleteAsync(int shoppingCartItemId);
    }
}
