namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public partial class UpdateCategoryDto : CreateCategoryDto
    {
        public int CategoryId { get; set; }
    }

    public partial class CategoryDto : UpdateCategoryDto
    {

    }
}
