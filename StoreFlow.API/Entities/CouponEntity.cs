using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    /* Coupons can be Storewide, Category, or by Product */
    public class CouponEntity
    {
        [Key]
        public int CouponId { get; set; }

        [Required, MaxLength(30)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        [Required, MaxLength(20)]
        public string DiscountType { get; set; } = "Percent";

        public decimal DiscountValue { get; set; }

        public int? ProductId { get; set; }
        public ProductEntity? Product { get; set; }

        public int? CategoryId { get; set; }
        public CategoryEntity? Category { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
