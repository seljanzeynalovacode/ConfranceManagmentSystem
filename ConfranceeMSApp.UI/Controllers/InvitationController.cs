using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher, Student, Guest")]
public class InvitationController : Controller
{
    private readonly IInvitationService _invitationService;

    public InvitationController(IInvitationService invitationService)
    {
        _invitationService = invitationService;
    }

    // GET: Invitation
    public async Task<IActionResult> Index()
    {
        var models = await _invitationService.GetAllAsync();
        return View(models);
    }

    // GET: Invitation/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Invitation/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvitationDto dto)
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
        await _invitationService.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Invitation/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _invitationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // GET: Invitation/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _invitationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Invitation/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, InvitationDto dto)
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
        await _invitationService.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: Invitation/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _invitationService.GetByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST: Invitation/Delete/{id}
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _invitationService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
