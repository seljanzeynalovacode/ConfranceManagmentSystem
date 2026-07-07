using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(OrganizerConfiguration))]
public class Organizer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } 

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
