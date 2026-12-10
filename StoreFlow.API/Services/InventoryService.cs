using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly AppDbContext _context;

        public InventoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<InventoryDto>> GetAllAsync()
        {
            var items = await _context.Inventory
                .Include(x => x.Product)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.ProductName = x.Product?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<InventoryDto?> GetByIdAsync(int inventoryId)
        {
            var entity = await _context.Inventory
                .Include(x => x.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.InventoryId == inventoryId);
            if (entity == null) throw new NotFoundException(nameof(InventoryEntity), inventoryId);
            var dto = entity.ToDto();
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            return dto;
        }

        public async Task<InventoryDto> CreateAsync(CreateInventoryDto dto)
        {
            var entity = dto.ToEntity();
            _context.Inventory.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<InventoryDto> UpdateAsync(int inventoryId, UpdateInventoryDto dto)
        {
            var entity = await _context.Inventory.FindAsync(inventoryId);
            if (entity == null) throw new NotFoundException(nameof(InventoryEntity), inventoryId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int inventoryId)
        {
            var entity = await _context.Inventory.FindAsync(inventoryId);
            if (entity == null) throw new NotFoundException(nameof(InventoryEntity), inventoryId);
            _context.Inventory.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

