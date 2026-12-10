using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var items = await _context.Orders
                .Include(x => x.Customer)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CustomerName = x.Customer == null ? string.Empty : (x.Customer.FirstName + " " + x.Customer.LastName).Trim();
                return dto;
            }).ToList();
        }

        public async Task<OrderDto?> GetByIdAsync(int orderId)
        {
            var entity = await _context.Orders
                .Include(x => x.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderId == orderId);
            if (entity == null) throw new NotFoundException(nameof(OrderEntity), orderId);
            var dto = entity.ToDto();
            dto.CustomerName = entity.Customer == null ? string.Empty : (entity.Customer.FirstName + " " + entity.Customer.LastName).Trim();
            return dto;
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            var entity = dto.ToEntity();
            _context.Orders.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<OrderDto> UpdateAsync(int orderId, UpdateOrderDto dto)
        {
            var entity = await _context.Orders.FindAsync(orderId);
            if (entity == null) throw new NotFoundException(nameof(OrderEntity), orderId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int orderId)
        {
            var entity = await _context.Orders.FindAsync(orderId);
            if (entity == null) throw new NotFoundException(nameof(OrderEntity), orderId);
            _context.Orders.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

