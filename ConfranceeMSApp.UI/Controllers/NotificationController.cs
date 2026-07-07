using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher, Student, Guest")]
public class NotificationController : Controller
{
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET: Notification
    public async Task<IActionResult> Index()
    {
        var models = await _notificationService.GetAllAsync();
        return View(models);
    }

    // GET: Notification/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Notification/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NotificationDto dto)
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
        await _notificationService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Notification/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _notificationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // GET: Notification/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _notificationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Notification/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, NotificationDto dto)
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
        await _notificationService.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Notification/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _notificationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Notification/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _notificationService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
