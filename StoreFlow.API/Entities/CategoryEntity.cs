using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Entities
{
    public class CategoryEntity
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<SubCategoryEntity> SubCategories { get; set; } = new List<SubCategoryEntity>();

        public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
    }
}
