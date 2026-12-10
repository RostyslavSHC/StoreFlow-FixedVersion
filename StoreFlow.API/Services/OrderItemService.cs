using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly AppDbContext _context;

        public OrderItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderItemDto>> GetAllAsync()
        {
            var items = await _context.OrderItems
                .Include(x => x.Order)
                .Include(x => x.Product)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.OrderName = x.Order == null ? string.Empty : "#" + x.Order.OrderId;
                dto.ProductName = x.Product?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<OrderItemDto?> GetByIdAsync(int orderItemId)
        {
            var entity = await _context.OrderItems
                .Include(x => x.Order)
                .Include(x => x.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderItemId == orderItemId);
            if (entity == null) throw new NotFoundException(nameof(OrderItemEntity), orderItemId);
            var dto = entity.ToDto();
            dto.OrderName = entity.Order == null ? string.Empty : "#" + entity.Order.OrderId;
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            return dto;
        }

        public async Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto)
        {
            var entity = dto.ToEntity();
            _context.OrderItems.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<OrderItemDto> UpdateAsync(int orderItemId, UpdateOrderItemDto dto)
        {
            var entity = await _context.OrderItems.FindAsync(orderItemId);
            if (entity == null) throw new NotFoundException(nameof(OrderItemEntity), orderItemId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int orderItemId)
        {
            var entity = await _context.OrderItems.FindAsync(orderItemId);
            if (entity == null) throw new NotFoundException(nameof(OrderItemEntity), orderItemId);
            _context.OrderItems.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

