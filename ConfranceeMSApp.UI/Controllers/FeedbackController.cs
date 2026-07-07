using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher, Student, Guest")]
public class FeedbackController : Controller
{
    private readonly IFeedbackService _feedbackService;

    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    public async Task<IActionResult> Index()
    {
        var models = await _feedbackService.GetAllAsync();
        return View(models);
    }

    // GET: Feedback/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Feedback/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FeedbackDto dto)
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
        await _feedbackService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Feedback/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _feedbackService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // GET: Feedback/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _feedbackService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Feedback/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, FeedbackDto dto)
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
        await _feedbackService.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Feedback/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _feedbackService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Feedback/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _feedbackService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
