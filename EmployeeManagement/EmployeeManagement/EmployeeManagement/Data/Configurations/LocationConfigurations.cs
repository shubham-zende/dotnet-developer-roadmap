using EmployeeManagement.Data.Seed;
using EmployeeManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Name).IsUnique();

            builder.HasData(SeedData.Countries);
        }
    }

    public class StateConfiguration : IEntityTypeConfiguration<State>
    {
        public void Configure(EntityTypeBuilder<State> builder)
        {
            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(s => new { s.CountryId, s.Name }).IsUnique();

            builder.HasOne(s => s.Country)
                   .WithMany(c => c.States)
                   .HasForeignKey(s => s.CountryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(SeedData.States);
        }
    }

    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => new { c.StateId, c.Name }).IsUnique();

            builder.HasOne(c => c.State)
                   .WithMany(s => s.Cities)
                   .HasForeignKey(c => c.StateId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(SeedData.Cities);
        }
    }

    public class PincodeConfiguration : IEntityTypeConfiguration<Pincode>
    {
        public void Configure(EntityTypeBuilder<Pincode> builder)
        {
            builder.Property(p => p.Code).IsRequired().HasMaxLength(6).IsFixedLength();

            // Same code may map to several cities, but never to the same city twice.
            builder.HasIndex(p => new { p.Code, p.CityId }).IsUnique();

            builder.HasOne(p => p.City)
                   .WithMany(c => c.Pincodes)
                   .HasForeignKey(p => p.CityId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(SeedData.Pincodes);
        }
    }
}
