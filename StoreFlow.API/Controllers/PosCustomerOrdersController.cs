using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Controllers
{
    /* CUSTOEMR ORDERS Controller
     * Customers can manage returns their orders
     *  - Order is pending review once return is initiated
     *  - Customer may select a specific item or the entire order
     *  - Must provide a reason for the return
     */
    [Authorize]
    [ApiController]
    [Route("api/orders")]
    public class PosCustomerOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PosCustomerOrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("{orderId:int}/request-return")]
        public async Task<IActionResult> RequestReturn(int orderId, [FromBody] ReturnRequestDto req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Reason))
                return BadRequest("A return reason is required.");

            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();
            if (!string.Equals(order.Status, "Delivered", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only delivered orders can be requested for return.");

            var orderItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            var chosen = (req.SelectedItemIds != null && req.SelectedItemIds.Count > 0)
                ? orderItems.Where(oi => req.SelectedItemIds.Contains(oi.OrderItemId)).ToList()
                : orderItems;

            if (chosen.Count == 0)
                return BadRequest("Select at least one item to return.");

            var itemSummary = string.Join(", ", chosen.Select(i => $"{i.Product?.Name ?? $"Item #{i.ProductId}"} (x{i.Quantity})"));
            var prodIdsTag = string.Join(",", chosen.Select(i => i.ProductId));
            order.Status = "ReturnRequested";
            order.ReturnReason = $"{req.Reason.Trim()} | Items: {itemSummary} [ProductIds:{prodIdsTag}]";
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderId, order.Status, message = "Return request submitted for review." });
        }
    }
}

