using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using System.Text.Json;

namespace StoreFlow.Client.Controllers
{
    public partial class OrdersController
    {
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Manage(string? orderStatus = null)
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var allOrders = await client.GetFromJsonAsync<List<OrderDto>>("api/orders/admin/all") ?? new List<OrderDto>();

            ViewBag.AllOrders = allOrders;
            ViewBag.OrderStatus = string.IsNullOrWhiteSpace(orderStatus) ? "All" : orderStatus;

            var filtered = string.IsNullOrWhiteSpace(orderStatus) || orderStatus == "All"
                ? allOrders
                : allOrders.Where(o => string.Equals(o.Status, orderStatus, StringComparison.OrdinalIgnoreCase)).ToList();

            return View("Manage", filtered);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStage(int orderId, string status, string? currentFilter = null)
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var resp = await client.PostAsync($"api/orders/admin/{orderId}/status?status={Uri.EscapeDataString(status)}", null);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Could not update order status." : msg.Trim('"');
            }
            else
            {
                var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
                bool backOrdered = body.TryGetProperty("backOrdered", out var bo) && bo.GetBoolean();
                string message = body.TryGetProperty("message", out var m) ? (m.GetString() ?? "Order updated.") : "Order updated.";
                TempData[backOrdered ? "Error" : "Success"] = message;
            }
            return RedirectToAction(nameof(Manage), new { orderStatus = currentFilter });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkSetStage(List<int> orderIds, string? currentFilter = null)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                TempData["Error"] = "Select at least one order for bulk processing.";
                return RedirectToAction(nameof(Manage), new { orderStatus = currentFilter });
            }

            var req = new BulkOrderStatusRequest
            {
                OrderIds = orderIds,
                AdvanceNext = true
            };

            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var resp = await client.PostAsJsonAsync("api/orders/admin/bulk-status", req);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Bulk update failed." : msg.Trim('"');
            }
            else
            {
                var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
                int backOrdered = body.TryGetProperty("backOrdered", out var bo) ? bo.GetInt32() : 0;
                string message = body.TryGetProperty("message", out var m) ? (m.GetString() ?? "Bulk update completed.") : "Bulk update completed.";
                TempData[backOrdered > 0 ? "Error" : "Success"] = message;
            }
            return RedirectToAction(nameof(Manage), new { orderStatus = currentFilter });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestRestock(int orderId, string? currentFilter = null)
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var resp = await client.PostAsync($"api/orders/admin/{orderId}/restock", null);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Restock request failed." : msg.Trim('"');
            }
            else
            {
                var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
                string message = body.TryGetProperty("message", out var m) ? (m.GetString() ?? "Restock completed.") : "Restock completed.";
                TempData["Success"] = message;
            }
            return RedirectToAction(nameof(Manage), new { orderStatus = currentFilter });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestReturn(int orderId, List<int> selectedItemIds, string reasonCategory, string? customNote = null, string? returnUrl = null)
        {
            if (selectedItemIds == null || selectedItemIds.Count == 0)
            {
                TempData["Error"] = "Please select at least one item to return.";
                return RedirectToAction(nameof(Details), new { id = orderId, returnUrl });
            }

            string combinedReason = string.IsNullOrWhiteSpace(customNote)
                ? reasonCategory
                : $"{reasonCategory}: {customNote.Trim()}";

            if (string.IsNullOrWhiteSpace(combinedReason))
            {
                TempData["Error"] = "Please select or enter a reason for your return.";
                return RedirectToAction(nameof(Details), new { id = orderId, returnUrl });
            }

            var req = new ReturnRequestDto
            {
                Reason = combinedReason,
                SelectedItemIds = selectedItemIds
            };

            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var resp = await client.PostAsJsonAsync($"api/orders/{orderId}/request-return", req);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Could not submit return request." : msg.Trim('"');
            }
            else
            {
                TempData["Success"] = "Return request submitted! Our team will review it shortly.";
            }
            return RedirectToAction(nameof(Details), new { id = orderId, returnUrl });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveReturn(int orderId, bool isDefective = false, string? currentFilter = null)
        {
            var client = HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>().CreateClient("IdentityApi");
            var resp = await client.PostAsync($"api/orders/admin/{orderId}/approve-return?isDefective={isDefective}", null);
            if (!resp.IsSuccessStatusCode)
            {
                var msg = await resp.Content.ReadAsStringAsync();
                TempData["Error"] = string.IsNullOrWhiteSpace(msg) ? "Could not approve return." : msg.Trim('"');
            }
            else
            {
                var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
                string message = body.TryGetProperty("message", out var m) ? (m.GetString() ?? "Return approved.") : "Return approved.";
                TempData["Success"] = message;
            }
            return RedirectToAction(nameof(Manage), new { orderStatus = currentFilter });
        }
    }
}

