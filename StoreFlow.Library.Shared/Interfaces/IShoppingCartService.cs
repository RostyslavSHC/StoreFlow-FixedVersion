using StoreFlow.Library.Shared.Attributes;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Library.Shared.Interfaces
{
    /* Need to manage shopping carts */
    [ApiRoute("api/shoppingcarts")]
    public interface IShoppingCartService
    {
        [HttpGet]
        Task<List<ShoppingCartDto>> GetAllAsync();

        [HttpGet("{shoppingCartId}")]
        Task<ShoppingCartDto?> GetByIdAsync(int shoppingCartId);

        [HttpPost]
        Task<ShoppingCartDto> CreateAsync(CreateShoppingCartDto dto);

        [HttpPut("{shoppingCartId}")]
        Task<ShoppingCartDto> UpdateAsync(int shoppingCartId, UpdateShoppingCartDto dto);

        [HttpDelete("{shoppingCartId}")]
        Task DeleteAsync(int shoppingCartId);
    }
}
