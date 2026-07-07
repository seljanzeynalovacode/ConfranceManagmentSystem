using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(LocationConfiguration))]
public class Location : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
