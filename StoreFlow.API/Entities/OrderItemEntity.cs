using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Entities
{
    public class OrderItemEntity
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public OrderEntity? Order { get; set; }

        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        [MaxLength(30)]
        public string? CouponCode { get; set; }

        public decimal DiscountAmount { get; set; }

        [NotMapped]
        public decimal LineTotal => (Quantity * UnitPrice) - DiscountAmount;
    }
}
