using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    public class ProductEntity
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(50)]
        public string Sku { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Barcode { get; set; }

        public decimal TaxRate { get; set; } = 13m;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal Rating { get; set; } = 4.5m;

        public int ReviewCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }
        public CategoryEntity? Category { get; set; }

        public int? SubCategoryId { get; set; }
        public SubCategoryEntity? SubCategory { get; set; }
    }
}
