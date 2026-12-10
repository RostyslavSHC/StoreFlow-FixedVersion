using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    public class OrderEntity
    {
        [Key]
        public int OrderId { get; set; }

        [Required, MaxLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        public int? CustomerId { get; set; }
        public CustomerEntity? Customer { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public decimal SubTotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }

        [Required, MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [MaxLength(250)]
        public string? ReturnReason { get; set; }

        public bool IsDefectiveReturn { get; set; } = false;

        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
    }
}
