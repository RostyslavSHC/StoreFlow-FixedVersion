using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{customerId}")]
        public async Task<ActionResult<CustomerDto>> GetById(int customerId)
            => Ok(await _service.GetByIdAsync(customerId));

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { customerId = created.CustomerId }, created);
        }

        [HttpPut("{customerId}")]
        public async Task<ActionResult<CustomerDto>> Update(int customerId, [FromBody] UpdateCustomerDto dto)
            => Ok(await _service.UpdateAsync(customerId, dto));

        [HttpDelete("{customerId}")]
        public async Task<IActionResult> Delete(int customerId)
        {
            await _service.DeleteAsync(customerId);
            return NoContent();
        }
    }
}
