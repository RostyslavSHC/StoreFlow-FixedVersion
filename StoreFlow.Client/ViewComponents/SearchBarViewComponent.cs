using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.ViewComponents
{
    public class SearchBarViewComponent : ViewComponent
    {
        private readonly ICategoryService? _service;

        public SearchBarViewComponent(ICategoryService? service = null)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = new List<CategoryDto>();
            if (_service != null)
            {
                try
                {
                    items = (await _service.GetAllAsync()).Where(x => x.IsActive).ToList();
                }
                catch
                {
                }
            }
            ViewBag.ActiveCategoryId = HttpContext.Request.Query["categoryId"].ToString();
            ViewBag.SearchTerm = HttpContext.Request.Query["search"].ToString();
            return View(items);
        }
    }
}

