using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{

    public partial class CouponsController : Controller
    {
        private readonly ICouponService _service;
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CouponsController(ICouponService service, IProductService productService, ICategoryService categoryService)
        {
            _service = service;
            _productService = productService;
            _categoryService = categoryService;
        }

        private async Task PopulateSelectListsAsync(CouponFormViewModel vm)
        {
            vm.SelectLists["ProductId"] = new SelectList(await _productService.GetAllAsync(), "ProductId", "Name", vm.ProductId);
            vm.SelectLists["CategoryId"] = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name", vm.CategoryId);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search = null, int page = 1, int pageSize = 12)
        {
            var items = await _service.GetAllAsync();
            ViewBag.SearchTerm = search;
            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(x => (x.Description != null && x.Description.Contains(search, StringComparison.OrdinalIgnoreCase)) || (x.Code != null && x.Code.Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();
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
            var vm = new CouponFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CouponFormViewModel vm)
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
        public async Task<IActionResult> Edit(int id, CouponFormViewModel vm)
        {
            if (id != vm.CouponId) return BadRequest();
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

