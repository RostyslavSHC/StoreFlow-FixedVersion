using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Client.Mappings;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{
    [Authorize]
    public partial class OrdersController : Controller
    {
        private readonly IOrderService _service;
        private readonly ICustomerService _customerService;
        private readonly IOrderItemService _orderItemService;

        public OrdersController(IOrderService service, ICustomerService customerService, IOrderItemService orderItemService)
        {
            _service = service;
            _customerService = customerService;
            _orderItemService = orderItemService;
        }

        private async Task PopulateSelectListsAsync(OrderFormViewModel vm)
        {
            vm.SelectLists["CustomerId"] = new SelectList(await _customerService.GetAllAsync(), "CustomerId", "Email", vm.CustomerId);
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
            ViewBag.ChildItems = (await _orderItemService.GetAllAsync()).Where(x => x.OrderId == id).ToList();
            return View(item);
        }

        [Authorize]
        public async Task<IActionResult> Create()
        {
            var vm = new OrderFormViewModel();
            await PopulateSelectListsAsync(vm);
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderFormViewModel vm)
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
        public async Task<IActionResult> Edit(int id, OrderFormViewModel vm)
        {
            if (id != vm.OrderId) return BadRequest();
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

