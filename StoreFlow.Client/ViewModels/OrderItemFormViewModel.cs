using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.ViewModels
{
    public class OrderItemFormViewModel : UpdateOrderItemDto
    {
        public Dictionary<string, IEnumerable<SelectListItem>> SelectLists { get; set; } = new();
    }
}
