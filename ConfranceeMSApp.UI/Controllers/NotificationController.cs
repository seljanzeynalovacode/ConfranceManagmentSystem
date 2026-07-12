using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;

[Authorize(Roles = "Admin, Teacher, Student, Guest")]
public class NotificationController : Controller
{
    private readonly INotificationService _notificationService;
    private readonly IEmailSenderService _emailSenderService; // 1. SMTP Servisini əlavə etdik

    // 2. Constructor-da hər iki servisi qəbul edirik
    public NotificationController(INotificationService notificationService, IEmailSenderService emailSenderService)
    {
        _notificationService = notificationService;
        _emailSenderService = emailSenderService;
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
    public async Task<IActionResult> Create(NotificationDto dto, string userEmail) // <-- userEmail parametrini bura əlavə etdik
    {
        ModelState.Remove("Id");
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        // 1. Bazaya bildirişi yazırıq
        await _notificationService.AddAsync(dto);

        try
        {
            // 2. Formdan gələn email boş deyilsə, SMTP ilə göndəririk
            if (!string.IsNullOrEmpty(userEmail))
            {
                string emailBody = $@"
                <h3>Konfrans İdarəetmə Sistemindən Yeni Bildiriş</h3>
                <p>{dto.Message}</p>  <hr/>
                <small>Bu mesaj sistem tərəfindən avtomatik göndərilmişdir.</small>";

                // SMTP göndərilir
                await _emailSenderService.SendEmailAsync(userEmail, emailBody);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SMTP Bildiriş xətası: {ex.Message}");
        }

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