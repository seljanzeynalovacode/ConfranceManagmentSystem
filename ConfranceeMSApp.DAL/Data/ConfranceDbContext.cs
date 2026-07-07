using ConfranceeMSApp.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ConfranceeMSApp.DAL.Data;

public class ConfranceDbContext : IdentityDbContext
{
    public ConfranceDbContext(DbContextOptions<ConfranceDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People { get; set; }
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<EventType> EventTypes { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Participation> Participations { get; set; }
    public DbSet<Invitation> Invitations { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Automatically discovers and applies all IEntityTypeConfiguration implementations from the assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConfranceDbContext).Assembly);
    }
}
