namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateDealDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string? BadgeText { get; set; }
        public decimal DiscountPercent { get; set; }
        public string BannerTheme { get; set; } = string.Empty;
        public bool IsSeasonal { get; set; }
        public bool ShowOnHome { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public int? CategoryId { get; set; }
        public int? ProductId { get; set; }
    }

    public partial class UpdateDealDto : CreateDealDto
    {
        public int DealId { get; set; }
    }

    public partial class DealDto : UpdateDealDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public CategoryDto? Category { get; set; }
        public ProductDto? Product { get; set; }
    }
}
