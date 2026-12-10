using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.API.Mappings;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var items = await _context.Products
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CategoryName = x.Category?.Name ?? string.Empty;
                dto.SubCategoryName = x.SubCategory?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int productId)
        {
            var entity = await _context.Products
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            var dto = entity.ToDto();
            dto.CategoryName = entity.Category?.Name ?? string.Empty;
            dto.SubCategoryName = entity.SubCategory?.Name ?? string.Empty;
            return dto;
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            await ValidateAsync(dto);
            var entity = dto.ToEntity();
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<ProductDto> UpdateAsync(int productId, UpdateProductDto dto)
        {
            var entity = await _context.Products.FindAsync(productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            if (dto.ProductId != productId) throw new BusinessRuleException("Product IDs do not match.");
            await ValidateAsync(dto, productId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int productId)
        {
            var entity = await _context.Products.FindAsync(productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            if (await _context.SaleItems.AnyAsync(s => s.ProductId == productId))
                throw new BusinessRuleException("This product is on a receipt. Set it inactive instead of deleting it.");
            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private async Task ValidateAsync(CreateProductDto dto, int id = 0)
        {
            dto.Sku = dto.Sku.Trim();
            dto.Name = dto.Name.Trim();
            dto.Barcode = string.IsNullOrWhiteSpace(dto.Barcode) ? null : dto.Barcode.Trim();
            if (dto.Sku.Length == 0 || dto.Name.Length == 0 || dto.Price < 0 || dto.Price != SaleCalculator.Money(dto.Price) || dto.TaxRate < 0 || dto.TaxRate > 100 || dto.TaxRate != SaleCalculator.Money(dto.TaxRate))
                throw new BusinessRuleException("Enter a name, SKU, valid price and tax rate (at most two decimal places).");
            if (await _context.Products.AnyAsync(p => p.ProductId != id && (p.Sku == dto.Sku || (dto.Barcode != null && p.Barcode == dto.Barcode))))
                throw new BusinessRuleException("SKU and barcode must be unique.");
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId))
                throw new BusinessRuleException("Choose an existing category.");
            if (dto.SubCategoryId.HasValue && !await _context.SubCategories.AnyAsync(c => c.SubCategoryId == dto.SubCategoryId && c.CategoryId == dto.CategoryId))
                throw new BusinessRuleException("The subcategory must belong to the selected category.");
        }
    }
}

