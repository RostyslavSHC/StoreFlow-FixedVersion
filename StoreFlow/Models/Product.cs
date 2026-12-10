using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.Models
{
    public class Product
    {
        // Primary key - Id of the product
        public int Id { get; set; }

        // Product name - Required, max length 150
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        // Product description - Optional, max length 500
        [StringLength(500)]
        public string? Description { get; set; }

        // Price - Can't be negative
        [Range(typeof(decimal), "0", "99999999.99")] // Range - Picks a number between integers/decimals, however, we want to use decimal for price, so we specify the type as decimal
        [Column(TypeName = "decimal(10,2)")] // Column - Define how to store value in database. TypeName - Specify the data type and precision for decimal values in database (10 digits total, 2 decimal places)
        public decimal Price { get; set; }

        // Stock quantity - Can't be negative
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        // Internal notes for Employees - max length 1000
        [StringLength(1000)]
        public string? Notes { get; set; }

        // Unique Product Code (Stock Keeping Unit)
        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;

        // Barcode
        [StringLength(50)]
        public string? Barcode { get; set; }

        // Foreign key to Category - Store CategoryId to create relationship between Product and Category
        public int CategoryId { get; set; }

        // Navigation property
        // Each product belongs to 1 category, and each category can have many products
        public Category? Category { get; set; } = null!;

    }
}
