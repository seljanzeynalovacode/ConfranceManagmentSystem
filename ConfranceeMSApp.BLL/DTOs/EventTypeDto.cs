namespace ConfranceeMSApp.BLL.DTOs;

public record EventTypeDto : BaseDto
{
    public string Name { get; set; }
    public string Description { get; set; } 
}
