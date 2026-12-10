using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class DealService : IDealService
    {
        private readonly AppDbContext _context;

        public DealService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DealDto>> GetAllAsync()
        {
            var items = await _context.Deals
                .Include(x => x.Category)
                .Include(x => x.Product)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CategoryName = x.Category?.Name ?? string.Empty;
                dto.ProductName = x.Product?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<DealDto?> GetByIdAsync(int dealId)
        {
            var entity = await _context.Deals
                .Include(x => x.Category)
                .Include(x => x.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DealId == dealId);
            if (entity == null) throw new NotFoundException(nameof(DealEntity), dealId);
            var dto = entity.ToDto();
            dto.CategoryName = entity.Category?.Name ?? string.Empty;
            dto.ProductName = entity.Product?.Name ?? string.Empty;
            return dto;
        }

        public async Task<DealDto> CreateAsync(CreateDealDto dto)
        {
            var entity = dto.ToEntity();
            _context.Deals.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<DealDto> UpdateAsync(int dealId, UpdateDealDto dto)
        {
            var entity = await _context.Deals.FindAsync(dealId);
            if (entity == null) throw new NotFoundException(nameof(DealEntity), dealId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int dealId)
        {
            var entity = await _context.Deals.FindAsync(dealId);
            if (entity == null) throw new NotFoundException(nameof(DealEntity), dealId);
            _context.Deals.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

