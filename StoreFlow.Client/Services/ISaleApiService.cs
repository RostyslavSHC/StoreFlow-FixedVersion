using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Services;

public interface ISaleApiService
{
    Task<List<CheckoutProductDto>> GetProductsAsync();
    Task<SaleDto> QuoteAsync(CheckoutRequestDto request);
    Task<SaleDto> CheckoutAsync(CheckoutRequestDto request, bool staff);
    Task<List<SaleDto>> GetAllAsync(string? search);
    Task<SaleDto?> GetByIdAsync(int id, Guid? token = null);
    Task<RefundDto> RequestRefundAsync(int id, RefundRequestDto request);
    Task<List<RefundDto>> GetRefundsAsync();
    Task<RefundDto> ReviewRefundAsync(int id, bool approve);
}
