using ConfranceeMSApp.DAL.Enums;

namespace ConfranceeMSApp.BLL.DTOs;

public record PersonDto : BaseDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public PersonRole Role { get; set; }
}
