using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateCustomerDto
    {
        public string? UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int LoyaltyPoints { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public partial class UpdateCustomerDto : CreateCustomerDto
    {
        public int CustomerId { get; set; }
    }

    public partial class CustomerDto : UpdateCustomerDto
    {
        [Display(Name = "Total Orders")]
        public int TotalOrders { get; set; }
        [Display(Name = "Total Spent")]
        [DataType(DataType.Currency)]
        public decimal TotalSpent { get; set; }
        public decimal CurrentCartValue { get; set; }
        [Display(Name = "Last Purchase")]
        [DataType(DataType.Date)]
        public DateTime? LastPurchaseDate { get; set; }
    }
}
