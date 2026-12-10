using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Controllers
{
    public partial class ShoppingCartItemsController
    {
        [HttpGet]
        public IActionResult AddToCart()
        {
            TempData["Success"] = "Welcome back! Click 'Add to Cart' on any item to add it to your cart.";
            return RedirectToAction("Index", "Products");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string? returnUrl = null)
        {
            await _service.CreateAsync(new CreateShoppingCartItemDto
            {
                ProductId = productId,
                Quantity = Math.Max(1, quantity)
            });
            TempData["Success"] = "Added to cart!";

            var target = !string.IsNullOrWhiteSpace(returnUrl)
                ? returnUrl
                : Request.Headers["Referer"].ToString();

            if (!string.IsNullOrWhiteSpace(target))
            {
                if (Url.IsLocalUrl(target))
                    return LocalRedirect(target);

                if (Uri.TryCreate(target, UriKind.Absolute, out var uri) &&
                    string.Equals(uri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
                    return LocalRedirect(uri.PathAndQuery);
            }

            return RedirectToAction("Index", "Products");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQty(int id, int quantity)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing != null)
            {
                await _service.UpdateAsync(id, new UpdateShoppingCartItemDto
                {
                    ShoppingCartItemId = id,
                    ShoppingCartId = existing.ShoppingCartId,
                    ProductId = existing.ProductId,
                    Quantity = Math.Max(1, quantity),
                    UnitPrice = existing.UnitPrice
                });
            }
            return RedirectToAction("Index", "ShoppingCarts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Item removed from cart.";
            return RedirectToAction("Index", "ShoppingCarts");
        }
    }
}

