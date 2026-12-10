using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    /* Can be applied Storewide, Category, or by specific Product */
    public class DealEntity
    {
        [Key]
        public int DealId { get; set; }

        [Required, MaxLength(120)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Subtitle { get; set; }

        [MaxLength(40)]
        public string? BadgeText { get; set; }

        public decimal DiscountPercent { get; set; }

        [MaxLength(40)]
        public string BannerTheme { get; set; } = "primary";

        public bool IsSeasonal { get; set; } = false;

        public bool ShowOnHome { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public int? CategoryId { get; set; }
        public CategoryEntity? Category { get; set; }

        public int? ProductId { get; set; }
        public ProductEntity? Product { get; set; }
    }
}
