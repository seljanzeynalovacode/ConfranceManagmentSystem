namespace ConfranceeMSApp.BLL.DTOs;

public record SignupDto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}
