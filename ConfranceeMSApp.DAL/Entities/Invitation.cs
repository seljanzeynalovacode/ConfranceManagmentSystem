using ConfranceeMSApp.DAL.Configurations;
using ConfranceeMSApp.DAL.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(InvitationConfiguration))]
public class Invitation : BaseEntity
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public InvitationStatus Status { get; set; }
    [DataType(DataType.DateTime)]
    public DateTime SendAt { get; set; }

    public ICollection<Participation> Participations { get; set; } = new List<Participation>();
}
