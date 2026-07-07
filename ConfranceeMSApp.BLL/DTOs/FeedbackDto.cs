namespace ConfranceeMSApp.BLL.DTOs;

public record FeedbackDto  : BaseDto
{
    public string EventId { get; set; }
    public string PersonId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }

}
