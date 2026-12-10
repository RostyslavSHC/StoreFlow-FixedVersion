using StoreFlow.API.Entities;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Mappings
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(this ProductEntity entity)
        {
            return new ProductDto
            {
                Sku = entity.Sku,
                Barcode = entity.Barcode,
                TaxRate = entity.TaxRate,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price,
                Rating = entity.Rating,
                ReviewCount = entity.ReviewCount,
                IsActive = entity.IsActive,
                CategoryId = entity.CategoryId,
                SubCategoryId = entity.SubCategoryId,
                ProductId = entity.ProductId,
                CategoryName = entity.Category != null ? entity.Category.Name : string.Empty,
                SubCategoryName = entity.SubCategory != null ? entity.SubCategory.Name : string.Empty,
            };
        }

        public static ProductEntity ToEntity(this CreateProductDto dto)
        {
            return new ProductEntity
            {
                Sku = dto.Sku,
                Barcode = dto.Barcode,
                TaxRate = dto.TaxRate,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Rating = dto.Rating,
                ReviewCount = dto.ReviewCount,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,
            };
        }

        public static void ApplyTo(this UpdateProductDto dto, ProductEntity entity)
        {
            entity.Sku = dto.Sku;
            entity.Barcode = dto.Barcode;
            entity.TaxRate = dto.TaxRate;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.Rating = dto.Rating;
            entity.ReviewCount = dto.ReviewCount;
            entity.IsActive = dto.IsActive;
            entity.CategoryId = dto.CategoryId;
            entity.SubCategoryId = dto.SubCategoryId;
            entity.ProductId = dto.ProductId;
        }
    }
}
