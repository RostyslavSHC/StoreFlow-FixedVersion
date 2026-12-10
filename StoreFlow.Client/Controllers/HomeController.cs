using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.Client.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ICategoryService _categoryService;
        private readonly ISubCategoryService _subCategoryService;
        private readonly IDealService _dealService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IInventoryService _inventoryService;

        public HomeController(IHttpClientFactory httpClientFactory, ICategoryService categoryService, ISubCategoryService subCategoryService, IDealService dealService, IProductService productService, IOrderService orderService, IInventoryService inventoryService)
        {
            _httpClientFactory = httpClientFactory;
            _categoryService = categoryService;
            _subCategoryService = subCategoryService;
            _dealService = dealService;
            _productService = productService;
            _orderService = orderService;
            _inventoryService = inventoryService;
        }

        public IActionResult Index(bool admin = false)
            => admin ? RedirectToAction(nameof(Store), new { admin = true }) : View("Landing");

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Manager,Admin")]
        public IActionResult Admin() => View();

        public async Task<IActionResult> Store(string? orderStatus = null, bool admin = false)
        {
            var list_Category = await _categoryService.GetAllAsync();
            var list_SubCategory = await _subCategoryService.GetAllAsync();
            var list_Deal = await _dealService.GetAllAsync();
            var list_Product = await _productService.GetAllAsync();

            ViewBag.SubNavItems = list_Category.Where(x => x.IsActive).ToList();
            ViewBag.SubNavChildItems = list_SubCategory.Where(x => x.IsActive).ToList();
            ViewBag.SpotlightItems = list_Deal.Where(x => x.IsActive).ToList();
            ViewBag.FeaturedItems = list_Product.Where(x => x.IsActive).ToList();

            bool showAdmin = User.IsInRole("Admin") && admin;
            ViewBag.ShowAdminDashboard = showAdmin;

            if (showAdmin)
            {
                var list_Order = await LoadAllOrdersForAdminAsync();
                var list_Inventory = await _inventoryService.GetAllAsync();
                ViewBag.Kpi_0 = list_Order.Where(x => x.Status != "Cancelled" && x.Status != "Returned").Sum(x => x.TotalAmount);
                ViewBag.Kpi_1 = list_Order.Where(x => x.Status == "Pending").Count();
                ViewBag.Kpi_2 = list_Inventory.Where(x => x.Available <= x.ReorderLevel).Count();
                ViewBag.Kpi_3 = list_Product.Where(x => x.IsActive).Count();
                ViewBag.OrderStatus = orderStatus ?? "All";
                var filteredOrders = string.IsNullOrWhiteSpace(orderStatus) || orderStatus == "All"
                    ? list_Order
                    : list_Order.Where(x => string.Equals(x.Status, orderStatus, StringComparison.OrdinalIgnoreCase)).ToList();
                ViewBag.RecentItems = filteredOrders.Take(10).ToList();
                ViewBag.AlertItems = list_Inventory.Where(x => x.Available <= x.ReorderLevel).ToList();
            }

            return View();
        }

        private async Task<List<OrderDto>> LoadAllOrdersForAdminAsync()
        {
            var client = _httpClientFactory.CreateClient("IdentityApi");
            return await client.GetFromJsonAsync<List<OrderDto>>("api/orders/admin/all") ?? new List<OrderDto>();
        }

        public IActionResult Privacy() => View();
    }
}

