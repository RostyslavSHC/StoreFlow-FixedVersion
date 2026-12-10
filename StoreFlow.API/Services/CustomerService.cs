using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var items = await _context.Customers
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x => x.ToDto()).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int customerId)
        {
            var entity = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId);
            if (entity == null) throw new NotFoundException(nameof(CustomerEntity), customerId);
            var dto = entity.ToDto();
            return dto;
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            var entity = dto.ToEntity();
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<CustomerDto> UpdateAsync(int customerId, UpdateCustomerDto dto)
        {
            var entity = await _context.Customers.FindAsync(customerId);
            if (entity == null) throw new NotFoundException(nameof(CustomerEntity), customerId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int customerId)
        {
            var entity = await _context.Customers.FindAsync(customerId);
            if (entity == null) throw new NotFoundException(nameof(CustomerEntity), customerId);
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

