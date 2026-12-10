namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateSubCategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
    }

    public partial class UpdateSubCategoryDto : CreateSubCategoryDto
    {
        public int SubCategoryId { get; set; }
    }

    public partial class SubCategoryDto : UpdateSubCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public CategoryDto? Category { get; set; }
    }
}
