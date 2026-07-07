namespace ConfranceeMSApp.BLL.DTOs;

public record NotificationDto : BaseDto
{
    public string EventId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public bool IsRead { get; set; } = false;
}
