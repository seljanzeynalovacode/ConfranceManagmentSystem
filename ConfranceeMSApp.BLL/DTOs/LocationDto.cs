namespace ConfranceeMSApp.BLL.DTOs;

public record LocationDto : BaseDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
}
