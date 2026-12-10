using StoreFlow.Library.Shared.DTOs;
namespace StoreFlow.API.Services;

public interface IStaffService
{
    Task<List<StaffDto>> GetAllAsync();
    Task<StaffDto> CreateAsync(CreateStaffDto dto);
}
