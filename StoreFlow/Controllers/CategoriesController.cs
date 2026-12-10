using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Models;
// using StoreFlow.Data;
using System.Net.Http.Json;

public class CategoriesController : Controller
{
    /*
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }
    */

    private readonly HttpClient _httpClient;

    public CategoriesController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5125/");
    }

















    // GET: CATEGORYS
    public async Task<IActionResult> Index()    
    {
        // return View(await _context.Categories.ToListAsync());
        var categories = await _httpClient.GetFromJsonAsync<List<Category>>("api/Categories");
        return View(categories);
    }

    // GET: CATEGORYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // var category = await _context.Categories
        //     .FirstOrDefaultAsync(m => m.Id == id);
        var response = await _httpClient.GetAsync($"api/Categories/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var category = await response.Content.ReadFromJsonAsync<Category>();








        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // GET: CATEGORYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // ---------------------------------------------------------
    // POST: CATEGORYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Category category)
    {
        if (ModelState.IsValid)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Categories", category);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                string error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("Name", error);
            }
            else
            {
                ModelState.AddModelError("", "Unable to create category.");
            }
        }
        return View(category);
    }

    // GET: CATEGORYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // var category = await _context.Categories.FindAsync(id);



        var response = await _httpClient.GetAsync($"api/Categories/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var category = await response.Content.ReadFromJsonAsync<Category>();



        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }

    // POST: CATEGORYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name")] Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Categories/{id}", category);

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
                ModelState.AddModelError("Name", error);
            }
            else
            {
                ModelState.AddModelError("", "Unable to update category.");
            }
        }

        return View(category);
    }

    // GET: CATEGORYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // var category = await _context.Categories
        //    .FirstOrDefaultAsync(m => m.Id == id);



        var response = await _httpClient.GetAsync($"api/Categories/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }

        response.EnsureSuccessStatusCode();

        var category = await response.Content.ReadFromJsonAsync<Category>();




        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: CATEGORYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        // If Id is empty, return error
        if (id == null)
        {
            return NotFound();
        }


        var response = await _httpClient.DeleteAsync(
        $"api/Categories/{id}");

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

            ModelState.AddModelError("", error);

            var category = await _httpClient
                .GetFromJsonAsync<Category>($"api/Categories/{id}");

            return View("Delete", category);
        }

        ModelState.AddModelError("", "Unable to delete category.");

        var existingCategory = await _httpClient
            .GetFromJsonAsync<Category>($"api/Categories/{id}");

        return View("Delete", existingCategory);
    }




    /*
     * private bool CategoryExists(int? id)
    {
        return _context.Categories.Any(e => e.Id == id);
    }
    */
}
