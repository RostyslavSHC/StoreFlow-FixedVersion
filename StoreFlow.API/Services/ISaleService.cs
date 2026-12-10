using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Services;

public interface ISaleService
{
    Task<List<CheckoutProductDto>> GetProductsAsync();
    Task<SaleDto> QuoteAsync(CheckoutRequestDto request);
    Task<SaleDto> CheckoutAsync(CheckoutRequestDto request, CheckoutType type, string? cashierId, string? cashierName);
    Task<List<SaleDto>> GetAllAsync(string? search);
    Task<SaleDto?> GetByIdAsync(int id, Guid? receiptToken, bool isStaff);
    Task<RefundDto> RequestRefundAsync(int saleId, RefundRequestDto request, string userId, string name);
    Task<List<RefundDto>> GetRefundsAsync();
    Task<RefundDto> ReviewRefundAsync(int refundId, bool approve, string userId, string name);
}
