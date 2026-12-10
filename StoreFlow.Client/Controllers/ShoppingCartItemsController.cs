using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{
    [Authorize]
    public partial class ShoppingCartItemsController : Controller
    {
        private readonly IShoppingCartItemService _service;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IProductService _productService;

        public ShoppingCartItemsController(IShoppingCartItemService service, IShoppingCartService shoppingCartService, IProductService productService)
        {
            _service = service;
            _shoppingCartService = shoppingCartService;
            _productService = productService;
        }

        private async Task PopulateSelectListsAsync(ShoppingCartItemFormViewModel vm)
        {
            vm.SelectLists["ShoppingCartId"] = new SelectList(await _shoppingCartService.GetAllAsync(), "ShoppingCartId", "ShoppingCartId", vm.ShoppingCartId);
            vm.SelectLists["ProductId"] = new SelectList(await _productService.GetAllAsync(), "ProductId", "Name", vm.ProductId);
        }

        public async Task<IActionResult> Index(string? search = null, int page = 1, int pageSize = 10)
        {
            var items = await _service.GetAllAsync();
            ViewBag.SearchTerm = search;
            var totalItems = items.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.PageSize = pageSize;
            return View(items.Skip((page - 1) * pageSize).Take(pageSize).ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [Authorize]
        public async Task<IActionResult> Create()
        {
            var vm = new ShoppingCartItemFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShoppingCartItemFormViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateSelectListsAsync(vm); return View(vm); }
            await _service.CreateAsync(vm.ToCreateDto());
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            var vm = item.ToFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ShoppingCartItemFormViewModel vm)
        {
            if (id != vm.ShoppingCartItemId) return BadRequest();
            if (!ModelState.IsValid) { await PopulateSelectListsAsync(vm); return View(vm); }
            await _service.UpdateAsync(id, vm.ToUpdateDto());
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

