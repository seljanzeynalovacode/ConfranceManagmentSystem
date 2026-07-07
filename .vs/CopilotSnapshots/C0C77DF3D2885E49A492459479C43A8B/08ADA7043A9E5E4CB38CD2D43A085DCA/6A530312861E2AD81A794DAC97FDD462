using ConfranceeMSApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConfranceeMSApp.DAL.Configurations;

public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(i => i.SendAt)
            .IsRequired();

        // Unique constraint: same event cannot have multiple invitations to the same person
        builder.HasIndex(i => new { i.EventId, i.PersonId })
            .IsUnique();

        // Invitation (1) - (many) Participation
        builder.HasMany(i => i.Participations)
            .WithOne(p => p.Invitation)
            .HasForeignKey(p => p.InvitationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Event and Person relationships are already configured in EventConfiguration/PersonConfiguration
    }
}
