using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConfranceeMSApp.UI.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public IActionResult LogIn()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogIn(LogInDto logInDto)
    {
        if (!ModelState.IsValid)
        {
            return View(logInDto);
        }
        var result = await _accountService.LogInAsync(logInDto);
        if (result)
        {
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Username or password is not correct");
            return View(logInDto);
        }
    }
    public IActionResult SignUp()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignUp(SignupDto signupDto)
    {
        if (!ModelState.IsValid)
        {
            return View(signupDto);
        }
        var result = await _accountService.SignUpAsync(signupDto);
        if (result)
        {
            return RedirectToAction("LogIn");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Sign up failed. Please try again.");
            return View(signupDto);
        }
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignOut()
    {
        await _accountService.SignoutAsync();
        return RedirectToAction("LogIn", "Account");
    }
    [HttpGet]
    [Authorize(Roles = "Admin, Teacher")]
    public async Task<IActionResult> AssignRole(string id)
    {
        var model = new UserRoleDto
        {
            Id = id,
            Roles = (await _accountService.GetRolesAsync())
                        .Select(x => x.Name)
                        .ToList(),

            SelectedRole = await _accountService.GetRolesByUsernameAsync(id)
        };

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(UserRoleDto model)
    {
        var roles = model.SelectedRole != null ? model.SelectedRole.ToList() : new List<string>();

        await _accountService.AssignRoles(model.Id, roles);

        return RedirectToAction("Roles", "Account");
    }
    [Authorize(Roles = "Admin, Teacher")]
    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await _accountService.GetUsersAsync();
        return View(users);
    }
    [Authorize(Roles = "Admin, Teacher")]
    [HttpGet]
    public async Task<IActionResult> Roles()
    {
        var roles = await _accountService.GetRolesAsync();
        return View(roles); 
    }


    [HttpGet]
    [Authorize(Roles = "Admin, Teacher")]
    public IActionResult CreateRole()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRole(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            ModelState.AddModelError("", "Role name cannot be empty!");
            return View();
        }

        var result = await _accountService.AddRoleAsync(roleName);
        if (result)
        {
            return RedirectToAction("Roles"); // Artıq bura yönləndirir!
        }

        ModelState.AddModelError("", "This role already exists.");
        return View();
    }

    [Authorize(Roles = "Admin, Teacher")]
    [HttpGet]
    public async Task<IActionResult> EditRole(string id)
    {
        var role = await _accountService.GetRoleByIdAsync(id);
        if (role == null) return NotFound();
        return View(role);
    }

    // 4. Rolu Redaktə Etmək (Edit - Post)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRole(RoleDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _accountService.UpdateRoleAsync(dto);
        if (result) return RedirectToAction("Roles");

        ModelState.AddModelError("", "Error updating role.");
        return View(dto);
    }

    [Authorize(Roles = "Admin, Teacher")]
    [HttpGet]
    public async Task<IActionResult> RoleDetails(string id)
    {
        var role = await _accountService.GetRoleByIdAsync(id);
        if (role == null) return NotFound();
        return View(role);
    }
    [Authorize(Roles = "Admin, Teacher")]

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRole(string roleName)
    {
        await _accountService.DeleteRoleAsync(roleName);
        return RedirectToAction("Roles");
    }
}
