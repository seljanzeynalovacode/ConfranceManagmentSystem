namespace ConfranceeMSApp.BLL.DTOs;

public record EventDto : BaseDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string LocationId { get; set; }
    public string LocationName { get; set; }
    public string EventTypeId { get; set; }
    public string OrganizerId { get; set; }
}
