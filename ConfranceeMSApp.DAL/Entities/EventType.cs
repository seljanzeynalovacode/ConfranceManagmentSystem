using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(EventTypeConfiguration))]
public class EventType : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; } = string.Empty;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
