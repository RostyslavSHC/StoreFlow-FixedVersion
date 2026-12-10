namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateShoppingCartDto
    {
        public int CustomerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public partial class UpdateShoppingCartDto : CreateShoppingCartDto
    {
        public int ShoppingCartId { get; set; }
    }

    public partial class ShoppingCartDto : UpdateShoppingCartDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public CustomerDto? Customer { get; set; }
    }
}
