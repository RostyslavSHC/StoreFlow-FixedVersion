namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string DiscountType { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public int? ProductId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
    }

    public partial class UpdateCouponDto : CreateCouponDto
    {
        public int CouponId { get; set; }
    }

    public partial class CouponDto : UpdateCouponDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public ProductDto? Product { get; set; }
        public CategoryDto? Category { get; set; }
    }
}
