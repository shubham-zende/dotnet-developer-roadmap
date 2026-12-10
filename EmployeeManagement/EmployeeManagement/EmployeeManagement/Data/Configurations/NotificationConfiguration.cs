using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Data.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(n => n.EmployeeName).IsRequired().HasMaxLength(100);
            builder.Property(n => n.Channel).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Message).IsRequired().HasMaxLength(500);
            builder.Property(n => n.LastError).HasMaxLength(1000);

            // Store enums as readable text instead of numbers.
            builder.Property(n => n.EventType).HasConversion<string>().HasMaxLength(30);
            builder.Property(n => n.Status).HasConversion<string>().HasMaxLength(20);

            builder.Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(n => n.Status);                    // retry job: find Failed rows
            builder.HasIndex(n => new { n.Channel, n.IsRead }); // in-app unread count
        }
    }
}
