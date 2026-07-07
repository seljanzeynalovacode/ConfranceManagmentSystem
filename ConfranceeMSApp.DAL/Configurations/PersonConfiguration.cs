using ConfranceeMSApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConfranceeMSApp.DAL.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Phone)
            .HasMaxLength(20);

        builder.Property(p => p.Role)
            .HasConversion<string>() // enum -> string kimi saxlanır (oxunaqlı olsun deyə)
            .HasMaxLength(30);

        // Person <-> IdentityUser : One-to-One
        builder.HasIndex(p => p.UserId)
            .IsUnique();

        builder.HasOne(p => p.User)
            .WithOne()
            .HasForeignKey<Person>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Person (1) - (many) Invitation
        builder.HasMany(p => p.Invitations)
            .WithOne(i => i.Person)
            .HasForeignKey(i => i.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // Person (1) - (many) Feedback
        builder.HasMany(p => p.Feedbacks)
            .WithOne(f => f.Person)
            .HasForeignKey(f => f.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
