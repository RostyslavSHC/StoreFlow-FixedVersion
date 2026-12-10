using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Client.Services;
using StoreFlow.Client.ViewModels;
using StoreFlow.Library.Shared.Exceptions;

namespace StoreFlow.Client.Controllers;

[Authorize(Roles = "Admin")]
public class StaffController : Controller
{
    private readonly IStaffApiService _service;
    public StaffController(IStaffApiService service) => _service = service;
    public async Task<IActionResult> Index() => View(new StaffViewModel { Staff = await _service.GetAllAsync() });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StaffViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CreateAsync(model.NewStaff);
                TempData["Success"] = "Staff account created. They can now sign in with their own password.";
                return RedirectToAction(nameof(Index));
            }
            catch (ApiValidationException ex) { ModelState.AddModelError("", ex.Message); }
        }
        model.NewStaff.Password = "";
        ModelState.Remove("NewStaff.Password");
        model.Staff = await _service.GetAllAsync();
        return View("Index", model);
    }
}
