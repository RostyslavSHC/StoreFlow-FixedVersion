using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.ViewComponents
{
    public class CartBadgeViewComponent : ViewComponent
    {
        private readonly IShoppingCartItemService? _itemService;

        public CartBadgeViewComponent(IShoppingCartItemService? itemService = null)
        {
            _itemService = itemService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User?.Identity?.IsAuthenticated != true || _itemService == null)
            {
                return Content("0");
            }

            try
            {
                var items = await _itemService.GetAllAsync();
                return Content(items.Sum(x => x.Quantity).ToString());
            }
            catch
            {
                return Content("0");
            }
        }
    }
}

