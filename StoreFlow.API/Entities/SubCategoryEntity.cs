using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    public class SubCategoryEntity
    {
        [Key]
        public int SubCategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }
        public CategoryEntity? Category { get; set; }

        public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
    }
}
