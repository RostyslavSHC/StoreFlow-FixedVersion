using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateShoppingCartItemDto
    {
        public int ShoppingCartId { get; set; }
        public int ProductId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "UnitPrice cannot be negative.")]
        public decimal UnitPrice { get; set; }
        public string? CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
    }

    public partial class UpdateShoppingCartItemDto : CreateShoppingCartItemDto
    {
        public int ShoppingCartItemId { get; set; }
    }

    public partial class ShoppingCartItemDto : UpdateShoppingCartItemDto
    {
        public string ShoppingCartName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public ShoppingCartDto? ShoppingCart { get; set; }
        public ProductDto? Product { get; set; }
        public decimal LineTotal { get; set; }
    }
}
