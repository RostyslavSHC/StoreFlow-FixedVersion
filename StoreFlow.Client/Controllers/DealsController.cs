using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{

    public partial class DealsController : Controller
    {
        private readonly IDealService _service;
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public DealsController(IDealService service, ICategoryService categoryService, IProductService productService)
        {
            _service = service;
            _categoryService = categoryService;
            _productService = productService;
        }

        private async Task PopulateSelectListsAsync(DealFormViewModel vm)
        {
            vm.SelectLists["CategoryId"] = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name", vm.CategoryId);
            vm.SelectLists["ProductId"] = new SelectList(await _productService.GetAllAsync(), "ProductId", "Name", vm.ProductId);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId = null, string? search = null, int page = 1, int pageSize = 10)
        {
            var items = await _service.GetAllAsync();
            var list_Category = await _categoryService.GetAllAsync();
            ViewBag.Filter_CategoryId = new SelectList(list_Category, "CategoryId", "Name", categoryId);
            ViewBag.Selected_CategoryId = categoryId;
            if (categoryId.HasValue)
                items = items.Where(x => x.CategoryId == categoryId.Value).ToList();
            ViewBag.SearchTerm = search;
            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(x => (x.Title != null && x.Title.Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();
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
            var vm = new DealFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DealFormViewModel vm)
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
        public async Task<IActionResult> Edit(int id, DealFormViewModel vm)
        {
            if (id != vm.DealId) return BadRequest();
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

