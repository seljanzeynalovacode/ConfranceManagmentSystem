namespace ConfranceeMSApp.BLL.DTOs;

public record ParticipationDto : BaseDto
{
    public string InvitationId { get; set; }
    public DateTime CheckInTime { get; set; }
}
