using ConfranceeMSApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConfranceeMSApp.DAL.Configurations;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Comment)
            .HasMaxLength(1000);

        builder.Property(f => f.Rating)
            .IsRequired();

        builder.HasCheckConstraint("CK_Feedback_Rating", "[Rating] >= 1 AND [Rating] <= 5");

        // Bir insan bir event üçün bir dəfə feedback versin (istəyə görə)
        builder.HasIndex(f => new { f.EventId, f.PersonId })
            .IsUnique();

        // Event və Person əlaqələri EventConfiguration/PersonConfiguration-da təyin olunub
    }
}
