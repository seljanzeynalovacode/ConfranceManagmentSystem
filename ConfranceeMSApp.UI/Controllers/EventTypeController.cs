using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;

[Authorize(Roles = "Admin, Teacher")]
public class EventTypeController : Controller
{
    private readonly IEventTypeService _eventTypeService;

    public EventTypeController(IEventTypeService eventTypeService)
    {
        _eventTypeService = eventTypeService;
    }

    // GET: EventType
    public async Task<IActionResult> Index()
    {
        var models = await _eventTypeService.GetAllAsync();
        return View(models);
    }

    // GET: EventType/Create
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventTypeDto dto)
    {
        ModelState.Remove("Id");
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
        await _eventTypeService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _eventTypeService.GetByIdAsync(id);
        if (model == null)
            return NotFound();
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _eventTypeService.GetByIdAsync(id);
        if (model == null)
            return NotFound();
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, EventTypeDto dto)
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
        await _eventTypeService.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _eventTypeService.GetByIdAsync(id);
        if (model == null)
            return NotFound();
        return View(model);
    }
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _eventTypeService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}