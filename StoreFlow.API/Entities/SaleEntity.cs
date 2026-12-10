using System.ComponentModel.DataAnnotations;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Entities;

public class SaleEntity
{
    public int SaleId { get; set; }
    [MaxLength(40)] public string ReceiptNumber { get; set; } = "";
    public Guid RequestId { get; set; }
    public Guid ReceiptToken { get; set; } = Guid.NewGuid();
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public CheckoutType CheckoutType { get; set; }
    [MaxLength(450)] public string? CashierUserId { get; set; }
    [MaxLength(256)] public string CashierName { get; set; } = "Self-checkout";
    public PaymentMethod PaymentMethod { get; set; }
    public decimal? CashReceived { get; set; }
    public decimal? ChangeDue { get; set; }
    [MaxLength(30)] public string? PromotionCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal Total { get; set; }
    public ICollection<SaleItemEntity> Items { get; set; } = new List<SaleItemEntity>();
    public ICollection<RefundEntity> Refunds { get; set; } = new List<RefundEntity>();
}

public class SaleItemEntity
{
    public int SaleItemId { get; set; }
    public int SaleId { get; set; }
    public SaleEntity Sale { get; set; } = null!;
    public int ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;
    // Save product details now so old receipts dont change later
    [MaxLength(150)] public string ProductName { get; set; } = "";
    [MaxLength(50)] public string Sku { get; set; } = "";
    [MaxLength(50)] public string? Barcode { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal LineTotal { get; set; }
}

public class RefundEntity
{
    public int RefundId { get; set; }
    public int SaleId { get; set; }
    public SaleEntity Sale { get; set; } = null!;
    [MaxLength(20)] public string Status { get; set; } = "Pending";
    [MaxLength(250)] public string Reason { get; set; } = "";
    [MaxLength(450)] public string RequestedByUserId { get; set; } = "";
    [MaxLength(256)] public string RequestedBy { get; set; } = "";
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    [MaxLength(450)] public string? ReviewedByUserId { get; set; }
    [MaxLength(256)] public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
    public ICollection<RefundItemEntity> Items { get; set; } = new List<RefundItemEntity>();
}

public class RefundItemEntity
{
    public int RefundItemId { get; set; }
    public int RefundId { get; set; }
    public RefundEntity Refund { get; set; } = null!;
    public int SaleItemId { get; set; }
    public SaleItemEntity SaleItem { get; set; } = null!;
    public int Quantity { get; set; }
    public bool Restock { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }
}
