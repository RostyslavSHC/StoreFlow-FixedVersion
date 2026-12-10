using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{
    [Authorize]
    public partial class OrderItemsController : Controller
    {
        private readonly IOrderItemService _service;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrderItemsController(IOrderItemService service, IOrderService orderService, IProductService productService)
        {
            _service = service;
            _orderService = orderService;
            _productService = productService;
        }

        private async Task PopulateSelectListsAsync(OrderItemFormViewModel vm)
        {
            vm.SelectLists["OrderId"] = new SelectList(await _orderService.GetAllAsync(), "OrderId", "OrderId", vm.OrderId);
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

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var vm = new OrderItemFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderItemFormViewModel vm)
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
        public async Task<IActionResult> Edit(int id, OrderItemFormViewModel vm)
        {
            if (id != vm.OrderItemId) return BadRequest();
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

