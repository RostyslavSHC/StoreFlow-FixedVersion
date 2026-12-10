using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class PosOrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly PosCustomerContextHelper _customerContext;

        public PosOrderService(AppDbContext context, PosCustomerContextHelper customerContext)
        {
            _context = context;
            _customerContext = customerContext;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var cust = await _customerContext.GetOrCreateCurrentCustomerAsync();

            var items = await _context.Orders
                .Include(x => x.Customer)
                .AsNoTracking()
                .Where(x => x.CustomerId == cust.CustomerId)
                .OrderByDescending(x => x.OrderDate)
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
            dto.CustomerName = entity.Customer == null ? "Guest" : $"{entity.Customer.FirstName} {entity.Customer.LastName}".Trim();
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
            var entity = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (entity == null) throw new NotFoundException(nameof(OrderEntity), orderId);

            if (entity.Status != "Cancelled")
            {
                foreach (var line in entity.Items)
                {
                    var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == line.ProductId);
                    if (inv != null)
                    {
                        inv.OnHand += line.Quantity;
                        inv.LastUpdated = DateTime.UtcNow;
                    }
                }
                entity.Status = "Cancelled";
                await _context.SaveChangesAsync();
            }
        }
    }
}


