using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using StoreFlow.Library.Shared.DTOs;
using System.Text.Json;

namespace StoreFlow.Client.Controllers
{
    public partial class InventoryController
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (string.Equals(context.ActionDescriptor.RouteValues["action"], nameof(Index), StringComparison.OrdinalIgnoreCase))
            {
                await PopulateBackOrderBacklogAsync();
            }
            await base.OnActionExecutionAsync(context, next);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestockProduct(int productId, int? quantity = null)
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var url = quantity.HasValue && quantity.Value > 0
                ? $"api/orders/admin/restock-product/{productId}?quantity={quantity.Value}"
                : $"api/orders/admin/restock-product/{productId}";

            var resp = await client.PostAsync(url, null);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Could not restock product." : msg.Trim('"');
            }
            else
            {
                var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
                string message = body.TryGetProperty("message", out var m) ? (m.GetString() ?? "Product restocked.") : "Product restocked.";
                TempData["Success"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        protected async Task PopulateBackOrderBacklogAsync()
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var backlog = new Dictionary<int, int>();
            var returned = new Dictionary<int, int>();
            var defective = new Dictionary<int, int>();

            try
            {
                var allOrders = await client.GetFromJsonAsync<List<OrderDto>>("api/orders/admin/all") ?? new List<OrderDto>();

                foreach (var ord in allOrders)
                {
                    bool isBackOrder = string.Equals(ord.Status, "BackOrder", StringComparison.OrdinalIgnoreCase);
                    bool isReturned = string.Equals(ord.Status, "Returned", StringComparison.OrdinalIgnoreCase);
                    if (!isBackOrder && !isReturned) continue;

                    var items = await client.GetFromJsonAsync<List<OrderItemDto>>($"api/orders/{ord.OrderId}/items") ?? new List<OrderItemDto>();
                    foreach (var it in items)
                    {
                        if (isBackOrder)
                            backlog[it.ProductId] = backlog.GetValueOrDefault(it.ProductId) + it.Quantity;

                        if (isReturned)
                        {
                            var retIds = ParseReturnedProductIds(ord.ReturnReason);
                            if (retIds.Count > 0 && !retIds.Contains(it.ProductId)) continue;

                            returned[it.ProductId] = returned.GetValueOrDefault(it.ProductId) + it.Quantity;
                            if (ord.IsDefectiveReturn)
                                defective[it.ProductId] = defective.GetValueOrDefault(it.ProductId) + it.Quantity;
                        }
                    }
                }
            }
            catch
            {
                // Fallback to empty maps if orders endpoint is unavailable
            }

            ViewBag.BacklogByProduct = backlog;
            ViewBag.ReturnedByProduct = returned;
            ViewBag.DefectiveByProduct = defective;
        }

        private static HashSet<int> ParseReturnedProductIds(string? reason)
        {
            var result = new HashSet<int>();
            if (string.IsNullOrWhiteSpace(reason)) return result;

            int start = reason.IndexOf("[ProductIds:", StringComparison.OrdinalIgnoreCase);
            if (start < 0) return result;
            start += "[ProductIds:".Length;
            int end = reason.IndexOf(']', start);
            if (end <= start) return result;

            foreach (var part in reason.Substring(start, end - start).Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part.Trim(), out int id)) result.Add(id);
            }
            return result;
        }
    }
}

