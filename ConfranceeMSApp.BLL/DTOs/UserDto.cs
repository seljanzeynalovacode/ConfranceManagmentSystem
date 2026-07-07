namespace ConfranceeMSApp.BLL.DTOs;

public record UserDto : BaseDto
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
}
