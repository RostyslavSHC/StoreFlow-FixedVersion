using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Entities
{
    public class CustomerEntity
    {
        [Key]
        public int CustomerId { get; set; }

        [MaxLength(450)]
        public string? UserId { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(25)]
        public string? Phone { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        public int LoyaltyPoints { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public int TotalOrders { get; set; }

        [NotMapped]
        public decimal TotalSpent { get; set; }

        [NotMapped]
        public decimal CurrentCartValue { get; set; }

        [NotMapped]
        public DateTime? LastPurchaseDate { get; set; }

        public ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
    }
}
