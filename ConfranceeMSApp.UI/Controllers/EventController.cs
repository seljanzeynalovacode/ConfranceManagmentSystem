using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher")]
public class EventController : Controller
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    // GET: Event
    public async Task<IActionResult> Index()
    {
        var models = await _eventService.GetAllAsync();
        return View(models);
    }

    // GET: Event/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Event/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventDto dto)
    {
        // 1. Controller validasiyasını keçmək üçün bunları silirik
        ModelState.Remove("Id");
        ModelState.Remove("LocationName");

        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        try
        {
            // 2. ⚠️ ƏSAS HƏLL: SQL-in yeni məkan yaratmağa çalışıb xəta verməməsi üçün
            // LocationName daxilindəki boş (null) dəyəri təmizləyirik.
            dto.LocationName = null!;

            await _eventService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Database error: {ex.Message}");
            return View(dto);
        }
    }

    // GET: Event/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _eventService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // GET: Event/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _eventService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Event/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, EventDto dto)
    {
        if (!ModelState.IsValid)
        {
            foreach (var item in ModelState)
            {
                Console.WriteLine(item.Key);
                foreach (var error in item.Value.Errors)
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }
            return View(dto);
        }
        await _eventService.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Event/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _eventService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Event/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _eventService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }


}
