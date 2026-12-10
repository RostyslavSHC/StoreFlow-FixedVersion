using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class PosCustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public PosCustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _context.Customers
                .Include(c => c.Orders)
                .AsNoTracking()
                .ToListAsync();

            var cartTotals = await _context.ShoppingCartItems
                .Include(i => i.ShoppingCart)
                .AsNoTracking()
                .Where(i => i.ShoppingCart != null)
                .GroupBy(i => i.ShoppingCart!.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    CartValue = g.Sum(x => (x.Quantity * x.UnitPrice) - x.DiscountAmount)
                })
                .ToDictionaryAsync(x => x.CustomerId, x => x.CartValue);

            return customers.Select(c =>
            {
                var dto = c.ToDto();
                var validOrders = c.Orders.Where(o => o.Status != "Cancelled").ToList();
                dto.TotalOrders = validOrders.Count;
                dto.TotalSpent = validOrders.Sum(o => o.TotalAmount);
                dto.LastPurchaseDate = validOrders
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => (DateTime?)o.OrderDate)
                    .FirstOrDefault();
                dto.CurrentCartValue = cartTotals.TryGetValue(c.CustomerId, out var cv) ? cv : 0m;
                return dto;
            }).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int customerId)
        {
            var c = await _context.Customers
                .Include(x => x.Orders)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId);
            if (c == null) throw new NotFoundException(nameof(CustomerEntity), customerId);

            var dto = c.ToDto();
            var validOrders = c.Orders.Where(o => o.Status != "Cancelled").ToList();
            dto.TotalOrders = validOrders.Count;
            dto.TotalSpent = validOrders.Sum(o => o.TotalAmount);
            dto.LastPurchaseDate = validOrders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => (DateTime?)o.OrderDate)
                .FirstOrDefault();
            dto.CurrentCartValue = await _context.ShoppingCartItems
                .Where(i => i.ShoppingCart != null && i.ShoppingCart.CustomerId == customerId)
                .SumAsync(x => (x.Quantity * x.UnitPrice) - x.DiscountAmount);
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


