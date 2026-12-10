using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly AppDbContext _context;

        public SubCategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SubCategoryDto>> GetAllAsync()
        {
            var items = await _context.SubCategories
                .Include(x => x.Category)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CategoryName = x.Category?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<SubCategoryDto?> GetByIdAsync(int subCategoryId)
        {
            var entity = await _context.SubCategories
                .Include(x => x.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SubCategoryId == subCategoryId);
            if (entity == null) throw new NotFoundException(nameof(SubCategoryEntity), subCategoryId);
            var dto = entity.ToDto();
            dto.CategoryName = entity.Category?.Name ?? string.Empty;
            return dto;
        }

        public async Task<SubCategoryDto> CreateAsync(CreateSubCategoryDto dto)
        {
            var entity = dto.ToEntity();
            _context.SubCategories.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<SubCategoryDto> UpdateAsync(int subCategoryId, UpdateSubCategoryDto dto)
        {
            var entity = await _context.SubCategories.FindAsync(subCategoryId);
            if (entity == null) throw new NotFoundException(nameof(SubCategoryEntity), subCategoryId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int subCategoryId)
        {
            var entity = await _context.SubCategories.FindAsync(subCategoryId);
            if (entity == null) throw new NotFoundException(nameof(SubCategoryEntity), subCategoryId);
            _context.SubCategories.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

