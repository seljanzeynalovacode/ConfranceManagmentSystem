using ConfranceeMSApp.BLL.DTOs;

namespace ConfranceeMSApp.BLL.Services.Interfaces;

public interface IAccountService
{
    Task<bool> LogInAsync(LogInDto logInDto);
    Task<string> AddUser(string email);
    Task<bool> DeleteUserAsync(string id);
    Task<List<UserDto>> GetUsersAsync();
    Task<UserDto> GetUserByEmailAsync(string email);
    Task<UserDto> GetUserByIdAsync(string id);
    Task<UserDto> GetUserByNameAsync(string username);

    Task<bool> SignUpAsync(SignupDto signupDto);
    Task SignoutAsync();

    Task<bool> AddRoleAsync(string role);
    Task<bool> UpdateRoleAsync(RoleDto dto);
    Task<bool> DeleteRoleAsync(string role);
    Task<List<RoleDto>> GetRolesAsync();
    Task<IList<string>> GetRolesByUsernameAsync(string id);
    Task<RoleDto> GetRoleByIdAsync(string id);

    Task<List<UserDto>> GetUserByRoleAsync(string role);
    Task<bool> AssignRoles(string id, List<string> roles);
    Task<bool> DeleteRoles(string id, List<string> roles);
}
