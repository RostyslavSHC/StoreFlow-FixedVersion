using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.Mappings
{
    public static class ProductViewModelMapper
    {
        public static ProductFormViewModel ToFormViewModel(this ProductDto dto)
        {
            return new ProductFormViewModel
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
                ProductId = dto.ProductId,
            };
        }

        public static CreateProductDto ToCreateDto(this ProductFormViewModel vm)
        {
            return new CreateProductDto
            {
                Sku = vm.Sku,
                Barcode = vm.Barcode,
                TaxRate = vm.TaxRate,
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Rating = vm.Rating,
                ReviewCount = vm.ReviewCount,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
                SubCategoryId = vm.SubCategoryId,
            };
        }

        public static UpdateProductDto ToUpdateDto(this ProductFormViewModel vm)
        {
            return new UpdateProductDto
            {
                Sku = vm.Sku,
                Barcode = vm.Barcode,
                TaxRate = vm.TaxRate,
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                Rating = vm.Rating,
                ReviewCount = vm.ReviewCount,
                IsActive = vm.IsActive,
                CategoryId = vm.CategoryId,
                SubCategoryId = vm.SubCategoryId,
                ProductId = vm.ProductId,
            };
        }
    }
}
