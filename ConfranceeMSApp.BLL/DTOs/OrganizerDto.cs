namespace ConfranceeMSApp.BLL.DTOs;

public record OrganizerDto : BaseDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
