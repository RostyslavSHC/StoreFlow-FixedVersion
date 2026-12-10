using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.API.Services;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/staff")]
public class StaffController : ControllerBase
{
    private readonly IStaffService _service;
    public StaffController(IStaffService service) => _service = service;
    [HttpGet] public async Task<ActionResult<List<StaffDto>>> Index() => Ok(await _service.GetAllAsync());
    [HttpPost] public async Task<ActionResult<StaffDto>> Create(CreateStaffDto dto) => Ok(await _service.CreateAsync(dto));
}
