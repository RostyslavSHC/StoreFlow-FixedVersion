using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Models;
// using StoreFlow.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

public class ProductsController : Controller
{
    /*
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    */


    private readonly HttpClient _httpClient;

    public ProductsController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5125/");
    }


    // GET: PRODUCTS
    public async Task<IActionResult> Index()    
    {
        /*
        var products = await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
        */

        var products = await _httpClient
            .GetFromJsonAsync<List<Product>>("api/Products");

        return View(products);
    }

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        /*
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        */

        var response = await _httpClient.GetAsync($"api/Products/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<Product>();




        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: PRODUCTS/Create
    public async Task<IActionResult> Create()
    {
        var categories = await _httpClient
            .GetFromJsonAsync<List<Category>>("api/Categories");

        ViewData["CategoryId"] = new SelectList(
            categories,
            "Id",
            "Name");

        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,StockQuantity,Notes,SKU,Barcode,CategoryId")] Product product)
    {
        if (ModelState.IsValid)
        {
            var response = await _httpClient.PostAsJsonAsync(
            "api/Products", product);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                string error = await response.Content.ReadAsStringAsync();

                if (error.Contains("SKU", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("SKU", error);
                }
                else if (error.Contains("barcode", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("Barcode", error);
                }
                else if (error.Contains("category", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("CategoryId", error);
                }
                else
                {
                    ModelState.AddModelError("", error);
                }
            }
            else
            {
                ModelState.AddModelError("", "Unable to create product.");
            }
        }


        var categories = await _httpClient
            .GetFromJsonAsync<List<Category>>("api/Categories");

        // Recreate dropdown when validation fails
        ViewData["CategoryId"] = new SelectList(
            categories,
            "Id",
            "Name",
            product.CategoryId);

        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // var product = await _context.Products.FindAsync(id);

        var response = await _httpClient.GetAsync($"api/Products/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<Product>();

        if (product == null)
        {
            return NotFound();
        }

        var categories = await _httpClient
            .GetFromJsonAsync<List<Category>>("api/Categories");

        ViewData["CategoryId"] = new SelectList(
              categories,
              "Id",
              "Name",
              product.CategoryId);


        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,Price,StockQuantity,Notes,SKU,Barcode,CategoryId")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/{id}", product);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                string error = await response.Content.ReadAsStringAsync();

                if (error.Contains("SKU", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("SKU", error);
                }
                else if (error.Contains("barcode", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("Barcode", error);
                }
                else if (error.Contains("category", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("CategoryId", error);
                }
                else
                {
                    ModelState.AddModelError("", error);
                }
            }
            else
            {
                ModelState.AddModelError("", "Unable to update product.");
            }
        }

        var categories = await _httpClient
            .GetFromJsonAsync<List<Category>>("api/Categories");

        ViewData["CategoryId"] = new SelectList(
            categories,
            "Id",
            "Name",
            product.CategoryId);

        return View(product);
    }



    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        /*
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        */
        var response = await _httpClient.GetAsync($"api/Products/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<Product>();





        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        /*
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
        */

        if (id == null)
        {
            return NotFound();
        }

        var response = await _httpClient.DeleteAsync($"api/Products/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        return RedirectToAction(nameof(Index));

    }

    /*
    private bool ProductExists(int? id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
    */
}
