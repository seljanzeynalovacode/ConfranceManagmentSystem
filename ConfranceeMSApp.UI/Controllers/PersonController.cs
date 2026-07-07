using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;
[Authorize(Roles = "Admin, Teacher")]
public class PersonController : Controller
{
    private readonly IPersonService _service;

    public PersonController(IPersonService personService)
    {
        _service = personService;
    }

    public async Task<IActionResult> Index()
    {
        var models = await _service.GetAllAsync();
        return View(models);
    }
    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonDto dto)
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

        await _service.AddAsync(dto);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(Guid id)
    {
        var model = await _service.GetByIdAsync(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var model = await _service.GetByIdAsync(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, PersonDto dto)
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
        await _service.UpdateAsync(Guid.Parse(id), dto);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var model = await _service.GetByIdAsync(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
