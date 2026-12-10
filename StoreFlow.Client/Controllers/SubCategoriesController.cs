using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{

    public partial class SubCategoriesController : Controller
    {
        private readonly ISubCategoryService _service;
        private readonly ICategoryService _categoryService;

        public SubCategoriesController(ISubCategoryService service, ICategoryService categoryService)
        {
            _service = service;
            _categoryService = categoryService;
        }

        private async Task PopulateSelectListsAsync(SubCategoryFormViewModel vm)
        {
            vm.SelectLists["CategoryId"] = new SelectList(await _categoryService.GetAllAsync(), "CategoryId", "Name", vm.CategoryId);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId = null, string? search = null, int page = 1, int pageSize = 15)
        {
            var items = await _service.GetAllAsync();
            var list_Category = await _categoryService.GetAllAsync();
            ViewBag.Filter_CategoryId = new SelectList(list_Category, "CategoryId", "Name", categoryId);
            ViewBag.Selected_CategoryId = categoryId;
            if (categoryId.HasValue)
                items = items.Where(x => x.CategoryId == categoryId.Value).ToList();
            ViewBag.SearchTerm = search;
            if (!string.IsNullOrWhiteSpace(search))
                items = items.Where(x => (x.Name != null && x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) || (x.Description != null && x.Description.Contains(search, StringComparison.OrdinalIgnoreCase))).ToList();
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
            var vm = new SubCategoryFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryFormViewModel vm)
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
        public async Task<IActionResult> Edit(int id, SubCategoryFormViewModel vm)
        {
            if (id != vm.SubCategoryId) return BadRequest();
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

