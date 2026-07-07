using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher")]
public class LocationController : Controller
{
    private readonly ILocationService _locationService;

    public LocationController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    // GET: Location/Index
    public async Task<IActionResult> Index()
    {
        var models = await _locationService.GetAllAsync();
        return View(models);
    }

    // GET: Location/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Location/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LocationDto dto)
    {
        ModelState.Remove("Id");
        if (!ModelState.IsValid)
        {
            return View(dto);
        }
        await _locationService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Location/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _locationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // GET: Location/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _locationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, LocationDto dto)
    {
        dto.Id = id.ToString();
        ModelState.Remove("Id"); 
        if (!ModelState.IsValid) return View(dto);

        await _locationService.UpdateAsync(id, dto);
        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _locationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Location/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _locationService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
