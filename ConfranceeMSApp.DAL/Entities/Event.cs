using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(EventConfiguration))]
public class Event : BaseEntity
{
 
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; }
    public Guid LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public Guid EventTypeId { get; set; }
    public EventType EventType { get; set; } = null!;
    public Guid OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;

    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
