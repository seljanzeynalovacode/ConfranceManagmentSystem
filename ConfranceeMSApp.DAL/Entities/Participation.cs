using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(ParticipationConfiguration))]
public class Participation : BaseEntity
{
    public Guid InvitationId { get; set; }
    public Invitation Invitation { get; set; } = null!;
    [DataType(DataType.DateTime)]
    public DateTime CheckInTime { get; set; } = DateTime.Now;

}
