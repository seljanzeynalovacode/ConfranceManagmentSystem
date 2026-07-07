using ConfranceeMSApp.DAL.Enums;

namespace ConfranceeMSApp.BLL.DTOs;

public record InvitationDto : BaseDto
{
    public string EventId { get; set; }
    public string PersonId { get; set; }
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTime SendAt { get; set; }

    public string? LocationName { get; set; }
}
