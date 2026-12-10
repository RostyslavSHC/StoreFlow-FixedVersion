using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly AppDbContext _context;

        public ShoppingCartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShoppingCartDto>> GetAllAsync()
        {
            var items = await _context.ShoppingCarts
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

        public async Task<ShoppingCartDto?> GetByIdAsync(int shoppingCartId)
        {
            var entity = await _context.ShoppingCarts
                .Include(x => x.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShoppingCartId == shoppingCartId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartEntity), shoppingCartId);
            var dto = entity.ToDto();
            dto.CustomerName = entity.Customer == null ? string.Empty : (entity.Customer.FirstName + " " + entity.Customer.LastName).Trim();
            return dto;
        }

        public async Task<ShoppingCartDto> CreateAsync(CreateShoppingCartDto dto)
        {
            var entity = dto.ToEntity();
            _context.ShoppingCarts.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<ShoppingCartDto> UpdateAsync(int shoppingCartId, UpdateShoppingCartDto dto)
        {
            var entity = await _context.ShoppingCarts.FindAsync(shoppingCartId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartEntity), shoppingCartId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int shoppingCartId)
        {
            var entity = await _context.ShoppingCarts.FindAsync(shoppingCartId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartEntity), shoppingCartId);
            _context.ShoppingCarts.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

