using ConfranceeMSApp.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConfranceeMSApp.DAL.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
  builder.HasKey(n => n.Id);

        builder.Property(n => n.Message)
    .IsRequired()
            .HasMaxLength(500);

        builder.Property(n => n.SentAt)
          .IsRequired();

        // Event relationship is configured in EventConfiguration
    }
}
