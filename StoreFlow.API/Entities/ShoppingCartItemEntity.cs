using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Entities
{
    public class ShoppingCartItemEntity
    {
        [Key]
        public int ShoppingCartItemId { get; set; }

        public int ShoppingCartId { get; set; }
        public ShoppingCartEntity? ShoppingCart { get; set; }

        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal UnitPrice { get; set; }

        [MaxLength(30)]
        public string? CouponCode { get; set; }

        public decimal DiscountAmount { get; set; }

        [NotMapped]
        public decimal LineTotal => (Quantity * UnitPrice) - DiscountAmount;
    }
}
