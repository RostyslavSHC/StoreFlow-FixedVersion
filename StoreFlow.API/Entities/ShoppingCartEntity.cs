using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    public class ShoppingCartEntity
    {
        [Key]
        public int ShoppingCartId { get; set; }

        public int CustomerId { get; set; }
        public CustomerEntity? Customer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ShoppingCartItemEntity> Items { get; set; } = new List<ShoppingCartItemEntity>();
    }
}
