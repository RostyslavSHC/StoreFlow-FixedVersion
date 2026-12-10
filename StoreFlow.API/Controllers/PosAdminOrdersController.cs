using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Controllers
{
    /* ADMIN ORDERS Controller
     * This is part of managing the dashboard and orders on the back end
     * for the ADMIN PANEL
     * Only ADMIN can view ALL orders
     * To simulate an order processing service:
     *      - Only ADMIN can progress an order to the next stage:
     *      - Stages: "Pending", "Packaging", "BackOrder", "Shipped", "Delivered", "Cancelled"
     *      - If an order has a shortage, it will be set to BackOrder
     *      - ADMIN can request a restock of inventory and retry shipping
     *      - Only ADMIN can approve returns:
     *              - Can restock to inventory
     *              - Mark as defective (can't be restocked)
     */
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/orders")]
    public class PosAdminOrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PosAdminOrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("admin/all")]
        public async Task<ActionResult<List<OrderDto>>> GetAllStoreOrders()
        {
            var items = await _context.Orders
                .Include(x => x.Customer)
                .AsNoTracking()
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            var dtos = items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CustomerName = x.Customer == null
                    ? string.Empty
                    : (x.Customer.FirstName + " " + x.Customer.LastName).Trim();
                return dto;
            }).ToList();

            return Ok(dtos);
        }

        [HttpPost("admin/{orderId:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromQuery] string status)
        {
            var allowed = new[] { "Pending", "Packaging", "BackOrder", "Shipped", "Delivered", "Cancelled" };
            if (!allowed.Contains(status, StringComparer.OrdinalIgnoreCase))
                return BadRequest("Invalid order status.");

            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            var nextStatus = allowed.First(v => v.Equals(status, StringComparison.OrdinalIgnoreCase));
            var prevStatus = order.Status ?? "Pending";

            if (nextStatus == "Shipped" && prevStatus != "Shipped" && prevStatus != "Delivered")
            {
                var shortage = await GetShortageMessageAsync(orderId);
                if (shortage != null)
                {
                    order.Status = "BackOrder";
                    await _context.SaveChangesAsync();
                    return Ok(new { order.OrderId, order.Status, backOrdered = true, message = $"Moved to BackOrder: {shortage}" });
                }

                await DeductOrderInventoryAsync(orderId);
            }

            if (nextStatus == "Cancelled" && prevStatus == "Shipped")
            {
                var orderItems = await _context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
                foreach (var item in orderItems)
                {
                    var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                    if (inv != null)
                    {
                        inv.OnHand += item.Quantity;
                        inv.LastUpdated = DateTime.UtcNow;
                    }
                }
            }

            order.Status = nextStatus;
            await _context.SaveChangesAsync();
            return Ok(new { order.OrderId, order.Status, backOrdered = false, message = $"Order {order.OrderNumber} updated to {nextStatus}." });
        }

        [HttpPost("admin/bulk-status")]
        public async Task<IActionResult> BulkUpdateOrderStatus([FromBody] BulkOrderStatusRequest req)
        {
            if (req?.OrderIds == null || req.OrderIds.Count == 0)
                return BadRequest("No orders selected.");

            var orders = await _context.Orders.Where(o => req.OrderIds.Contains(o.OrderId)).ToListAsync();
            int updated = 0;
            int backOrdered = 0;
            int skipped = 0;

            foreach (var order in orders)
            {
                var prevStatus = order.Status ?? "Pending";
                var nextStatus = req.AdvanceNext
                    ? prevStatus switch
                    {
                        "Pending" => "Packaging",
                        "Packaging" => "Shipped",
                        "BackOrder" => "Shipped",
                        "Shipped" => "Delivered",
                        _ => null
                    }
                    : req.Status;

                if (string.IsNullOrWhiteSpace(nextStatus))
                {
                    skipped++;
                    continue;
                }

                if (nextStatus == "Shipped" && prevStatus != "Shipped" && prevStatus != "Delivered")
                {
                    var shortage = await GetShortageMessageAsync(order.OrderId);
                    if (shortage != null)
                    {
                        order.Status = "BackOrder";
                        backOrdered++;
                        continue;
                    }
                    await DeductOrderInventoryAsync(order.OrderId);
                }

                order.Status = nextStatus;
                updated++;
            }

            await _context.SaveChangesAsync();
            var parts = new List<string>();
            if (updated > 0) parts.Add($"{updated} order(s) advanced to next stage");
            if (backOrdered > 0) parts.Add($"{backOrdered} moved to BackOrder due to insufficient stock");
            if (skipped > 0) parts.Add($"{skipped} skipped (already Delivered/Returned/Cancelled)");

            string msg = parts.Count > 0 ? string.Join("; ", parts) + "." : "No eligible orders selected.";
            return Ok(new { updated, backOrdered, skipped, message = msg });
        }

        [HttpPost("admin/{orderId:int}/restock")]
        public async Task<IActionResult> RequestRestockForOrder(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            var items = await _context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
            var allBacklogItems = await _context.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => oi.Order != null && oi.Order.Status == "BackOrder")
                .ToListAsync();

            int skusRestocked = 0;
            int unitsAdded = 0;

            foreach (var item in items)
            {
                var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv == null) continue;

                int totalBacklog = allBacklogItems.Where(b => b.ProductId == item.ProductId).Sum(b => b.Quantity);
                int available = inv.OnHand - inv.OnHold;
                if (available < Math.Max(item.Quantity, totalBacklog))
                {
                    int targetStock = totalBacklog + Math.Max(inv.ReorderLevel * 2, 15);
                    int restockQty = Math.Max(10, targetStock - inv.OnHand);
                    inv.OnHand += restockQty;
                    inv.LastUpdated = DateTime.UtcNow;
                    skusRestocked++;
                    unitsAdded += restockQty;
                }
            }

            await _context.SaveChangesAsync();
            string msg = skusRestocked > 0
                ? $"Restocked {skusRestocked} SKU(s) (+{unitsAdded} units covering backlog + safety stock). Ready to ship!"
                : "All items on this order already have sufficient stock.";
            return Ok(new { skusRestocked, unitsAdded, message = msg });
        }

        [HttpPost("admin/restock-product/{productId:int}")]
        public async Task<IActionResult> RestockProduct(int productId, [FromQuery] int? quantity = null)
        {
            var inv = await _context.Inventory.Include(i => i.Product).FirstOrDefaultAsync(i => i.ProductId == productId);
            if (inv == null) return NotFound("Inventory record not found.");

            int totalBacklog = await _context.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => oi.ProductId == productId && oi.Order != null && oi.Order.Status == "BackOrder")
                .SumAsync(oi => (int?)oi.Quantity) ?? 0;

            int suggestedQty = Math.Max(10, (totalBacklog + Math.Max(inv.ReorderLevel * 2, 15)) - inv.OnHand);
            int addQty = (quantity.HasValue && quantity.Value > 0) ? quantity.Value : suggestedQty;

            inv.OnHand += addQty;
            inv.LastUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                productId,
                added = addQty,
                newOnHand = inv.OnHand,
                backlog = totalBacklog,
                message = $"Restocked '{inv.Product?.Name}' by +{addQty} units (New OnHand: {inv.OnHand}, Backlog covered: {totalBacklog})."
            });
        }

        private async Task<string?> GetShortageMessageAsync(int orderId)
        {
            var orderItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv != null && (inv.OnHand - inv.OnHold) < item.Quantity)
                    return $"'{item.Product?.Name ?? $"Product #{item.ProductId}"}' (Available: {inv.OnHand - inv.OnHold}, Needed: {item.Quantity})";
            }
            return null;
        }

        private async Task DeductOrderInventoryAsync(int orderId)
        {
            var orderItems = await _context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
            foreach (var item in orderItems)
            {
                var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv != null)
                {
                    inv.OnHand = Math.Max(0, inv.OnHand - item.Quantity);
                    inv.LastUpdated = DateTime.UtcNow;
                }
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("admin/{orderId:int}/approve-return")]
        public async Task<IActionResult> ApproveReturn(int orderId, [FromQuery] bool isDefective = false)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (order == null) return NotFound();

            if (!string.Equals(order.Status, "ReturnRequested", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(order.Status, "Delivered", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Order is not eligible for return approval.");

            var allOrderItems = await _context.OrderItems.Where(oi => oi.OrderId == orderId).ToListAsync();
            var returnedProdIds = ParseReturnedProductIds(order.ReturnReason);
            var targetItems = returnedProdIds.Count > 0
                ? allOrderItems.Where(oi => returnedProdIds.Contains(oi.ProductId)).ToList()
                : allOrderItems;

            order.Status = "Returned";
            order.IsDefectiveReturn = isDefective;

            if (!isDefective)
            {
                foreach (var item in targetItems)
                {
                    var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                    if (inv != null)
                    {
                        inv.OnHand += item.Quantity;
                        inv.LastUpdated = DateTime.UtcNow;
                    }
                }
            }

            if (order.Customer != null)
            {
                decimal returnedSubTotal = targetItems.Sum(i => (i.Quantity * i.UnitPrice) - i.DiscountAmount);
                int pointsToDeduct = (int)Math.Floor(returnedSubTotal);
                order.Customer.LoyaltyPoints = Math.Max(0, order.Customer.LoyaltyPoints - pointsToDeduct);
            }

            await _context.SaveChangesAsync();
            string restockNote = isDefective
                ? $"Marked {targetItems.Count} item(s) as defective (quarantined; NOT restocked)."
                : $"Restocked {targetItems.Count} returned item(s) into inventory.";
            return Ok(new { order.OrderId, order.Status, message = $"Return approved for {order.OrderNumber}. {restockNote}" });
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


