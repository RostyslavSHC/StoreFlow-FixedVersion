using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Models
{
    public class Category
    {
        // Primary key
        public int Id { get; set; }

        // Category name - Required, max length 100
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation property 
        // 1 category can have many products
        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
