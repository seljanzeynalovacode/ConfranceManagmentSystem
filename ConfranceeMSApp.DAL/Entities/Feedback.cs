using ConfranceeMSApp.DAL.Configurations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(FeedbackConfiguration))]
public class Feedback : BaseEntity
{
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }
}
