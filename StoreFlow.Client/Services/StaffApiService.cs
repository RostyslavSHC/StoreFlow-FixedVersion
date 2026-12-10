using StoreFlow.Library.Shared.DTOs;
namespace StoreFlow.Client.Services;

public interface IStaffApiService
{
    Task<List<StaffDto>> GetAllAsync();
    Task<StaffDto> CreateAsync(CreateStaffDto request);
}

public class StaffApiService : IStaffApiService
{
    private readonly HttpClient _http;
    public StaffApiService(HttpClient http) => _http = http;
    public async Task<List<StaffDto>> GetAllAsync()
    {
        using var response = await _http.GetAsync("api/staff");
        return await ApiResponseReader.ReadAsync<List<StaffDto>>(response);
    }
    public async Task<StaffDto> CreateAsync(CreateStaffDto request)
    {
        using var response = await _http.PostAsJsonAsync("api/staff", request);
        return await ApiResponseReader.ReadAsync<StaffDto>(response);
    }
}
