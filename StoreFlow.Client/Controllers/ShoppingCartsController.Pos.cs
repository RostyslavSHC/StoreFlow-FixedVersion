using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StoreFlow.Library.Shared.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace StoreFlow.Client.Controllers
{
    public partial class ShoppingCartsController
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (string.Equals(context.ActionDescriptor.RouteValues["action"], nameof(Index), StringComparison.OrdinalIgnoreCase))
            {
                var itemSvc = HttpContext.RequestServices.GetRequiredService<IShoppingCartItemService>();
                ViewBag.CartItems = await itemSvc.GetAllAsync();
            }
            await base.OnActionExecutionAsync(context, next);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string couponCode)
        {
            if (string.IsNullOrWhiteSpace(couponCode))
            {
                TempData["Error"] = "Enter a coupon code.";
                return RedirectToAction(nameof(Index));
            }

            var client = CreateAuthClient();
            var resp = await client.PostAsync($"api/shoppingcarts/apply-coupon?code={Uri.EscapeDataString(couponCode.Trim())}", null);
            TempData[resp.IsSuccessStatusCode ? "Success" : "Error"] = resp.IsSuccessStatusCode
                ? $"Coupon '{couponCode.Trim().ToUpperInvariant()}' applied!"
                : await resp.Content.ReadAsStringAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var client = CreateAuthClient();
            var resp = await client.PostAsync("api/shoppingcarts/checkout", null);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = await resp.Content.ReadAsStringAsync();
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Order placed! Status: Pending.";
            return RedirectToAction("Index", "Orders");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WalkInCheckout()
        {
            var client = CreateAuthClient();
            var resp = await client.PostAsync("api/shoppingcarts/walkin-checkout", null);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = await resp.Content.ReadAsStringAsync();
                return RedirectToAction(nameof(Index));
            }

            var payload = await resp.Content.ReadFromJsonAsync<JsonElement>();
            int orderId = payload.TryGetProperty("orderId", out var idProp) ? idProp.GetInt32() : 0;
            string orderNumber = payload.TryGetProperty("orderNumber", out var numProp) ? (numProp.GetString() ?? "") : "";

            TempData["Success"] = $"Walk-In POS sale completed! Receipt: {orderNumber}";
            if (orderId > 0)
            {
                return RedirectToAction("Details", "Orders", new { id = orderId, returnUrl = Url.Action("Manage", "Orders") });
            }

            return RedirectToAction("Manage", "Orders");
        }

        private HttpClient CreateAuthClient()
        {
            var factory = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>();
            var client = factory.CreateClient("IdentityApi");
            var token = User.FindFirst("access_token")?.Value;
            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }
    }
}

