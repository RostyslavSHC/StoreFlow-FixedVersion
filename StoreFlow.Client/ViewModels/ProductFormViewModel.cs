using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.Client.ViewModels
{
    public class ProductFormViewModel : UpdateProductDto
    {
        public Dictionary<string, IEnumerable<SelectListItem>> SelectLists { get; set; } = new();
    }
}
