using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateInventoryDto
    {
        public int ProductId { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "OnHand cannot be negative.")]
        public int OnHand { get; set; }
        public int OnHold { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "ReorderLevel cannot be negative.")]
        public int ReorderLevel { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public partial class UpdateInventoryDto : CreateInventoryDto
    {
        public int InventoryId { get; set; }
    }

    public partial class InventoryDto : UpdateInventoryDto
    {
        public string ProductName { get; set; } = string.Empty;
        public ProductDto? Product { get; set; }
        public int Available { get; set; }
    }
}
