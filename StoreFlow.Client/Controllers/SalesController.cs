using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Client.Services;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Exceptions;

namespace StoreFlow.Client.Controllers;

public class SalesController : Controller
{
    private readonly ISaleApiService _service;
    public SalesController(ISaleApiService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Cashier,Manager,Admin")]
    public async Task<IActionResult> StaffCheckout()
        => View("Checkout", new CheckoutViewModel { IsStaffCheckout = true, PaymentMethod = PaymentMethod.Cash, Products = await _service.GetProductsAsync() });

    [HttpGet]
    public async Task<IActionResult> SelfCheckout()
        => View("Checkout", new CheckoutViewModel { Products = await _service.GetProductsAsync() });

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Cashier,Manager,Admin")]
    public Task<IActionResult> StaffCheckout(CheckoutViewModel model) => CompleteCheckout(model, true);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> SelfCheckout(CheckoutViewModel model) => CompleteCheckout(model, false);

    private async Task<IActionResult> CompleteCheckout(CheckoutViewModel model, bool staff)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var sale = await _service.CheckoutAsync(model, staff);
                return RedirectToAction(nameof(Receipt), new { id = sale.SaleId, token = staff ? (Guid?)null : sale.ReceiptToken });
            }
            catch (ApiValidationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        // Keep the cart when API refuses payment or stock, dont lose users items
        model.IsStaffCheckout = staff;
        model.Products = await _service.GetProductsAsync();
        model.TestCardCode = null;
        ModelState.Remove(nameof(model.TestCardCode));
        return View("Checkout", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Quote([FromBody] CheckoutRequestDto request)
    {
        if (!ModelState.IsValid) return BadRequest(new { message = "Check the product quantities and promotion code." });
        try { return Json(await _service.QuoteAsync(request)); }
        catch (ApiValidationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet]
    public async Task<IActionResult> Receipt(int id, Guid? token)
    {
        var sale = await _service.GetByIdAsync(id, token);
        if (sale == null) return NotFound();
        Response.Headers.CacheControl = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return View(sale);
    }

    [Authorize(Roles = "Cashier,Manager,Admin")]
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        return View(await _service.GetAllAsync(search));
    }

    [Authorize(Roles = "Cashier,Manager,Admin")]
    [HttpGet]
    public async Task<IActionResult> Refund(int id)
    {
        var sale = await _service.GetByIdAsync(id);
        if (sale == null) return NotFound();
        return View(new RefundViewModel { Sale = sale, Items = sale.Items.Select(i => new RefundItemRequestDto { SaleItemId = i.SaleItemId }).ToList() });
    }

    [Authorize(Roles = "Cashier,Manager,Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Refund(int id, RefundViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.RequestRefundAsync(id, model);
                TempData["Success"] = "Refund requested. A manager or administrator must approve it before stock or refunded totals change.";
                return RedirectToAction(nameof(Receipt), new { id });
            }
            catch (ApiValidationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        var sale = await _service.GetByIdAsync(id);
        if (sale == null) return NotFound();
        model.Sale = sale;
        return View(model);
    }

    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> Refunds() => View(await _service.GetRefundsAsync());

    [Authorize(Roles = "Manager,Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewRefund(int id, bool approve)
    {
        try
        {
            await _service.ReviewRefundAsync(id, approve);
            TempData["Success"] = approve ? "Refund approved and recorded. Eligible items were restocked. Payment is simulated." : "Refund rejected. Stock and refunded totals were not changed.";
        }
        catch (ApiValidationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Refunds));
    }
}
