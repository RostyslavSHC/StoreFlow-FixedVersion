using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class ShoppingCartItemService : IShoppingCartItemService
    {
        private readonly AppDbContext _context;

        public ShoppingCartItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShoppingCartItemDto>> GetAllAsync()
        {
            var items = await _context.ShoppingCartItems
                .Include(x => x.ShoppingCart)
                .Include(x => x.Product)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.ShoppingCartName = x.ShoppingCart == null ? string.Empty : "#" + x.ShoppingCart.ShoppingCartId;
                dto.ProductName = x.Product?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<ShoppingCartItemDto?> GetByIdAsync(int shoppingCartItemId)
        {
            var entity = await _context.ShoppingCartItems
                .Include(x => x.ShoppingCart)
                .Include(x => x.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShoppingCartItemId == shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);
            var dto = entity.ToDto();
            dto.ShoppingCartName = entity.ShoppingCart == null ? string.Empty : "#" + entity.ShoppingCart.ShoppingCartId;
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            return dto;
        }

        public async Task<ShoppingCartItemDto> CreateAsync(CreateShoppingCartItemDto dto)
        {
            var entity = dto.ToEntity();
            _context.ShoppingCartItems.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<ShoppingCartItemDto> UpdateAsync(int shoppingCartItemId, UpdateShoppingCartItemDto dto)
        {
            var entity = await _context.ShoppingCartItems.FindAsync(shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int shoppingCartItemId)
        {
            var entity = await _context.ShoppingCartItems.FindAsync(shoppingCartItemId);
            if (entity == null) throw new NotFoundException(nameof(ShoppingCartItemEntity), shoppingCartItemId);
            _context.ShoppingCartItems.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

