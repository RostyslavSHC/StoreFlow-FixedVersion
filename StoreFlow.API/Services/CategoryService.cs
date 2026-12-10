using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var items = await _context.Categories
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x => x.ToDto()).ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int categoryId)
        {
            var entity = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CategoryId == categoryId);
            if (entity == null) throw new NotFoundException(nameof(CategoryEntity), categoryId);
            var dto = entity.ToDto();
            return dto;
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var entity = dto.ToEntity();
            _context.Categories.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<CategoryDto> UpdateAsync(int categoryId, UpdateCategoryDto dto)
        {
            var entity = await _context.Categories.FindAsync(categoryId);
            if (entity == null) throw new NotFoundException(nameof(CategoryEntity), categoryId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int categoryId)
        {
            var entity = await _context.Categories.FindAsync(categoryId);
            if (entity == null) throw new NotFoundException(nameof(CategoryEntity), categoryId);
            _context.Categories.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

