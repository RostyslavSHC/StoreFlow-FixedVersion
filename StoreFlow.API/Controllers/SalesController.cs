using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.API.Services;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _service;
    public SalesController(ISaleService service) => _service = service;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string StaffName => User.FindFirstValue("display_name") ?? User.Identity?.Name ?? "Staff";
    private bool IsStaff => User.IsInRole("Cashier") || User.IsInRole("Manager") || User.IsInRole("Admin");

    [HttpGet("products")]
    public async Task<ActionResult<List<CheckoutProductDto>>> Products() => Ok(await _service.GetProductsAsync());

    [HttpPost("quote")]
    public async Task<ActionResult<SaleDto>> Quote(CheckoutRequestDto request) => Ok(await _service.QuoteAsync(request));

    [HttpPost("self-checkout")]
    public async Task<ActionResult<SaleDto>> SelfCheckout(CheckoutRequestDto request)
        => Ok(await _service.CheckoutAsync(request, CheckoutType.SelfCheckout, null, null));

    [Authorize(Roles = "Cashier,Manager,Admin")]
    [HttpPost("staff-checkout")]
    public async Task<ActionResult<SaleDto>> StaffCheckout(CheckoutRequestDto request)
        => Ok(await _service.CheckoutAsync(request, CheckoutType.Staff, UserId, StaffName));

    [Authorize(Roles = "Cashier,Manager,Admin")]
    [HttpGet]
    public async Task<ActionResult<List<SaleDto>>> Index(string? search) => Ok(await _service.GetAllAsync(search));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SaleDto>> Details(int id, Guid? receiptToken)
    {
        var sale = await _service.GetByIdAsync(id, receiptToken, IsStaff);
        return sale == null ? NotFound() : Ok(sale);
    }

    [Authorize(Roles = "Cashier,Manager,Admin")]
    [HttpPost("{id:int}/refunds")]
    public async Task<ActionResult<RefundDto>> RequestRefund(int id, RefundRequestDto request)
        => Ok(await _service.RequestRefundAsync(id, request, UserId, StaffName));

    [Authorize(Roles = "Manager,Admin")]
    [HttpGet("refunds")]
    public async Task<ActionResult<List<RefundDto>>> Refunds() => Ok(await _service.GetRefundsAsync());

    [Authorize(Roles = "Manager,Admin")]
    [HttpPost("refunds/{id:int}/review")]
    public async Task<ActionResult<RefundDto>> Review(int id, [FromQuery] bool approve)
        => Ok(await _service.ReviewRefundAsync(id, approve, UserId, StaffName));
}
