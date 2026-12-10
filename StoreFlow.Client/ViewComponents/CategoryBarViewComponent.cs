using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.ViewComponents
{
    public class CategoryBarViewComponent : ViewComponent
    {
        private readonly ICategoryService? _service;
        private readonly ISubCategoryService? _childService;

        public CategoryBarViewComponent(ICategoryService? service = null, ISubCategoryService? childService = null)
        {
            _service = service;
            _childService = childService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = new List<CategoryDto>();
            if (_service != null)
            {
                try
                {
                    items = (await _service.GetAllAsync()).Where(x => x.IsActive).Take(8).ToList();
                }
                catch
                {
                }
            }

            var subItems = new List<SubCategoryDto>();
            if (_childService != null)
            {
                try
                {
                    subItems = (await _childService.GetAllAsync()).Where(x => x.IsActive).ToList();
                }
                catch
                {
                }
            }

            ViewBag.ActiveCategoryId = HttpContext.Request.Query["categoryId"].ToString();
            ViewBag.ActiveSubCategoryId = HttpContext.Request.Query["subCategoryId"].ToString();
            ViewBag.ActiveDealsOnly = HttpContext.Request.Query["dealsOnly"].ToString();
            ViewBag.SubCategories = subItems;
            return View(items);
        }
    }
}

