using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(NotificationConfiguration))]
public class Notification : BaseEntity
{   
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
}
