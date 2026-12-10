using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);

            builder.Property(e => e.Email).IsRequired().HasMaxLength(256);
            builder.HasIndex(e => e.Email).IsUnique();

            // Speeds up the listing's name search.
            builder.HasIndex(e => e.Name);

            builder.Property(e => e.Pincode).IsRequired().HasMaxLength(6).IsFixedLength();
            builder.Property(e => e.PhotoFileName).HasMaxLength(100);

            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // A department or city in use cannot be deleted.
            builder.HasOne(e => e.Department)
                   .WithMany(d => d.Employees)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.City)
                   .WithMany()
                   .HasForeignKey(e => e.CityId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class EmployeeExperienceConfiguration : IEntityTypeConfiguration<EmployeeExperience>
    {
        public void Configure(EntityTypeBuilder<EmployeeExperience> builder)
        {
            builder.Property(x => x.CompanyName).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Designation).IsRequired().HasMaxLength(100);
            builder.Property(x => x.JobDescription).HasMaxLength(1000);
            builder.Property(x => x.StartDate).HasColumnType("date");
            builder.Property(x => x.EndDate).HasColumnType("date");

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_EmployeeExperiences_EndDate", "[EndDate] >= [StartDate]"));

            // Deleting an employee deletes their experience records.
            builder.HasOne(x => x.Employee)
                   .WithMany(e => e.Experiences)
                   .HasForeignKey(x => x.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
