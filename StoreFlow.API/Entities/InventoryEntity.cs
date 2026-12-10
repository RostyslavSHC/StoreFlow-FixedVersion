using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Entities
{
    /* Availability is a calculated field */
    public class InventoryEntity
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }

        public int OnHand { get; set; }

        public int OnHold { get; set; }

        [NotMapped]
        public int Available => OnHand - OnHold;

        public int ReorderLevel { get; set; } = 10;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
