using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Library.Shared.DTOs;

public enum PaymentMethod { Cash, DebitCard, CreditCard, GiftCard }
public enum CheckoutType { Staff, SelfCheckout }

public class CheckoutItemDto
{
    [Range(1, int.MaxValue)] public int ProductId { get; set; }
    [Range(1, 10000)] public int Quantity { get; set; }
}

public class CheckoutRequestDto
{
    public Guid RequestId { get; set; } = Guid.NewGuid();
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.DebitCard;
    [Range(typeof(decimal), "0", "99999999.99")] public decimal? CashReceived { get; set; }
    [StringLength(30)] public string? TestCardCode { get; set; }
    [StringLength(30)] public string? PromotionCode { get; set; }
    public List<CheckoutItemDto> Items { get; set; } = new();
}

public class CheckoutProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public string Sku { get; set; } = "";
    public string? Barcode { get; set; }
    public decimal Price { get; set; }
    public decimal TaxRate { get; set; }
    public int Available { get; set; }
}

public class SaleItemDto
{
    public int SaleItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string? Barcode { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
    public int RefundedQuantity { get; set; }
    public int PendingQuantity { get; set; }
    public int ReturnableQuantity => Quantity - RefundedQuantity - PendingQuantity;
}

public class SaleDto
{
    public int SaleId { get; set; }
    public string ReceiptNumber { get; set; } = "";
    public Guid ReceiptToken { get; set; }
    public DateTime SaleDate { get; set; }
    public CheckoutType CheckoutType { get; set; }
    public string CashierName { get; set; } = "Self-checkout";
    public PaymentMethod PaymentMethod { get; set; }
    public decimal? CashReceived { get; set; }
    public decimal? ChangeDue { get; set; }
    public string? PromotionCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal Total { get; set; }
    public decimal RefundedTotal { get; set; }
    public List<SaleItemDto> Items { get; set; } = new();
    public List<RefundDto> Refunds { get; set; } = new();
}

public class RefundItemRequestDto
{
    public int SaleItemId { get; set; }
    [Range(0, 10000)] public int Quantity { get; set; }
    public bool Restock { get; set; } = true;
}

public class RefundRequestDto
{
    [Required, StringLength(250)] public string Reason { get; set; } = "";
    public List<RefundItemRequestDto> Items { get; set; } = new();
}

public class RefundItemDto
{
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public bool Restock { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
}

public class RefundDto
{
    public int RefundId { get; set; }
    public int SaleId { get; set; }
    public string ReceiptNumber { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string Reason { get; set; } = "";
    public string RequestedBy { get; set; } = "";
    public DateTime RequestedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public List<RefundItemDto> Items { get; set; } = new();
}

public class CreateStaffDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; set; } = "";
    [Required, StringLength(100)] public string DisplayName { get; set; } = "";
    [Required] public string Role { get; set; } = "Cashier";
}

public class StaffDto
{
    public string UserId { get; set; } = "";
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "";
}
