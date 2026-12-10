using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Services;

// Same typed HttpClient approach as the Week 11 example
public class SaleApiService : ISaleApiService
{
    private readonly HttpClient _http;
    public SaleApiService(HttpClient http) => _http = http;
    public async Task<List<CheckoutProductDto>> GetProductsAsync()
    {
        using var response = await _http.GetAsync("api/sales/products");
        return await ApiResponseReader.ReadAsync<List<CheckoutProductDto>>(response);
    }
    public async Task<SaleDto> QuoteAsync(CheckoutRequestDto request)
    {
        using var response = await _http.PostAsJsonAsync("api/sales/quote", request);
        return await ApiResponseReader.ReadAsync<SaleDto>(response);
    }
    public async Task<SaleDto> CheckoutAsync(CheckoutRequestDto request, bool staff)
    {
        string action = staff ? "staff-checkout" : "self-checkout";
        using var response = await _http.PostAsJsonAsync($"api/sales/{action}", request);
        return await ApiResponseReader.ReadAsync<SaleDto>(response);
    }
    public async Task<List<SaleDto>> GetAllAsync(string? search)
    {
        using var response = await _http.GetAsync("api/sales?search=" + Uri.EscapeDataString(search ?? ""));
        return await ApiResponseReader.ReadAsync<List<SaleDto>>(response);
    }
    public async Task<SaleDto?> GetByIdAsync(int id, Guid? token = null)
    {
        using var response = await _http.GetAsync($"api/sales/{id}?receiptToken={token}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await ApiResponseReader.ReadAsync<SaleDto>(response);
    }
    public async Task<RefundDto> RequestRefundAsync(int id, RefundRequestDto request)
    {
        using var response = await _http.PostAsJsonAsync($"api/sales/{id}/refunds", request);
        return await ApiResponseReader.ReadAsync<RefundDto>(response);
    }
    public async Task<List<RefundDto>> GetRefundsAsync()
    {
        using var response = await _http.GetAsync("api/sales/refunds");
        return await ApiResponseReader.ReadAsync<List<RefundDto>>(response);
    }
    public async Task<RefundDto> ReviewRefundAsync(int id, bool approve)
    {
        using var response = await _http.PostAsync($"api/sales/refunds/{id}/review?approve={approve}", null);
        return await ApiResponseReader.ReadAsync<RefundDto>(response);
    }
}
