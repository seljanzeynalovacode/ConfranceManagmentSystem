using ConfranceeMSApp.BLL.DTOs;
using ConfranceeMSApp.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ConfranceeMSApp.BLL.Services.Implementations;

public class AccountService : IAccountService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    public async Task<bool> AddRoleAsync(string role)
    {
        if (await _roleManager.RoleExistsAsync(role))
            return false;


        var result = await _roleManager.CreateAsync(new IdentityRole(role));
        return result.Succeeded;
    }
    public async Task<string> AddUser(string email)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return existingUser.Id; // User already exists, return the existing user's ID
        }
        var username = email.Split("@")[0];
        var user = new IdentityUser
        {
            UserName = username,
            Email = email
        };
        var result = await _userManager.CreateAsync(user, "Salam123!");

        return result.Succeeded ? user.Id : string.Empty;
    }

    public async Task<bool> AssignRoles(string id, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return false;

        var result = await _userManager.AddToRolesAsync(user, roles);

        return result.Succeeded;
    }

    public async Task<bool> DeleteRoleAsync(string role)
    {
        var existingRole = await _roleManager.FindByNameAsync(role);

        if (existingRole == null)
            return false;

        var result = await _roleManager.DeleteAsync(existingRole);

        return result.Succeeded;
    }

    public async Task<bool> DeleteRoles(string id, List<string> roles)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return false;

        var result = await _userManager.RemoveFromRolesAsync(user, roles);

        return result.Succeeded;
    }


    public async Task<bool> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return false; // User not found
        }
        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }

    public async Task<RoleDto> GetRoleByIdAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);

        if (role == null)
            return null;

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name
        };
    }

    public async Task<List<RoleDto>> GetRolesAsync()
    {
        var roles = new List<RoleDto>();
        var dbRoles = await _roleManager.Roles.ToListAsync();
        foreach (var role in dbRoles)
        {
            var roleDto = new RoleDto()
            {
                Id = role.Id,
                Name = role.Name
            };
            roles.Add(roleDto);

        }
        return roles;
    }

    public async Task<IList<string>> GetRolesByUsernameAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        var userRoles = await _userManager.GetRolesAsync(user);
        return userRoles;
    }

    public async Task<UserDto> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return null; // User not found
        }
        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<UserDto> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return null; // User not found
        }
        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<UserDto> GetUserByNameAsync(string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        if (user == null)
        {
            return null; // User not found
        }
        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        };
    }

    public async Task<List<UserDto>> GetUserByRoleAsync(string role)
    {
        var users = await _userManager.GetUsersInRoleAsync(role);

        return users.Select(user => new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        }).ToList();
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        var users = _userManager.Users.ToList();
        var userDtos = users.Select(user => new UserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email
        }).ToList();
        return userDtos;
    }


    public async Task<bool> LogInAsync(LogInDto logInDto)
    {
        var result = await _signInManager.PasswordSignInAsync(
            logInDto.UserName,
            logInDto.Password,
            logInDto.RememberMe,
            lockoutOnFailure: false);

        return result.Succeeded;
    }

    public async Task SignoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<bool> SignUpAsync(SignupDto signupDto)
    {
        if (signupDto.Password != signupDto.ConfirmPassword)
        {
            return false;
        }

        var existingUser = await _userManager.FindByEmailAsync(signupDto.Email);
        if (existingUser != null)
        {
            return false;
        }

        var username = signupDto.Email.Split("@")[0];
        var user = new IdentityUser
        {
            UserName = username,
            Email = signupDto.Email
        };

        var result = await _userManager.CreateAsync(user, signupDto.Password);

        if (result.Succeeded)
        {
            // 1. Məntiqləri ləğv edirik: Əgər "Admin" rolu bazada yoxdursa, yaradırıq
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 2. Qeydiyyatdan keçən HƏR KƏSƏ birbaşa Admin rolu veririk
            await _userManager.AddToRoleAsync(user, "Admin");
        }

        return result.Succeeded;
    }

    public async Task<bool> UpdateRoleAsync(RoleDto dto)
    {
        var role = await _roleManager.FindByIdAsync(dto.Id);

        if (role == null)
            return false;

        role.Name = dto.Name;
        role.NormalizedName = dto.Name.ToUpper();

        var result = await _roleManager.UpdateAsync(role);

        return result.Succeeded;
    }
}
