using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{

    public partial class ProductsController : Controller
    {
        private readonly IProductService _service;
        private readonly ICategoryService _categoryService;
        private readonly ISubCategoryService _subCategoryService;
        private readonly IDealService _dealService;

        public ProductsController(IProductService service, ICategoryService categoryService, ISubCategoryService subCategoryService, IDealService dealService)
        {
            _service = service;
            _categoryService = categoryService;
            _subCategoryService = subCategoryService;
            _dealService = dealService;
        }

        private async Task PopulateSelectListsAsync(ProductFormViewModel vm)
        {
            vm.SelectLists["CategoryId"] = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name", vm.CategoryId);
            vm.SelectLists["SubCategoryId"] = new SelectList(await _subCategoryService.GetAllAsync(), "SubCategoryId", "Name", vm.SubCategoryId);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId = null, int? subCategoryId = null, string? search = null, bool dealsOnly = false, int page = 1, int pageSize = 12)
        {
            var items = await _service.GetAllAsync();
            var list_Category = await _categoryService.GetAllAsync();
            ViewBag.Filter_CategoryId = new SelectList(list_Category, "CategoryId", "Name", categoryId);
            ViewBag.Selected_CategoryId = categoryId;
            if (categoryId.HasValue)
                items = items.Where(x => x.CategoryId == categoryId.Value).ToList();
            var list_SubCategory = await _subCategoryService.GetAllAsync();
            ViewBag.Filter_SubCategoryId = new SelectList(list_SubCategory, "SubCategoryId", "Name", subCategoryId);
            ViewBag.Selected_SubCategoryId = subCategoryId;
            if (subCategoryId.HasValue)
                items = items.Where(x => x.SubCategoryId == subCategoryId.Value).ToList();
            if (dealsOnly)
            {
                var activeDeals = (await _dealService.GetAllAsync()).Where(d => d.IsActive && d.DiscountPercent > 0).ToList();
                items = items.Where(p => activeDeals.Any(d =>
                    d.ProductId == p.ProductId ||
                    (d.ProductId == null && d.CategoryId == p.CategoryId) ||
                    (d.ProductId == null && d.CategoryId == null))).ToList();
            }
            ViewBag.SearchTerm = search;
            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(x => (x.Name != null && x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) || (x.Description != null && x.Description.Contains(search, StringComparison.OrdinalIgnoreCase)) || (x.Sku != null && x.Sku.Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();
            var totalItems = items.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.PageSize = pageSize;
            return View(items.Skip((page - 1) * pageSize).Take(pageSize).ToList());
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var vm = new ProductFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateSelectListsAsync(vm); return View(vm); }
            await _service.CreateAsync(vm.ToCreateDto());
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            var vm = item.ToFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductFormViewModel vm)
        {
            if (id != vm.ProductId) return BadRequest();
            if (!ModelState.IsValid) { await PopulateSelectListsAsync(vm); return View(vm); }
            await _service.UpdateAsync(id, vm.ToUpdateDto());
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


