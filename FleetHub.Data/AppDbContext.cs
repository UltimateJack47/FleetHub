using FleetHub.Data.Entities;
using FleetHub.Data.Extensions;
using Microsoft.EntityFrameworkCore;

namespace FleetHub.Data;

public class AppDbContext : DbContext
{
    public DbSet<Manufacturer> Manufacturers { get; set; } = null!;
    
    public DbSet<Vehicle> Vehicles { get; set; } = null!;

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyUtcDateTimeConverter();

        modelBuilder.Entity<Vehicle>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasOne(x => x.Manufacturer)
                .WithMany(y=>y.Vehicles)
                .HasForeignKey(x => x.ManufacturerId);
            b.HasIndex(x => x.LicensePlate)
                .IsUnique();
            
            b.Property(x=>x.LicensePlate).IsRequired();
            b.Property(x=>x.BodyType).HasConversion<string>().IsRequired();
            b.Property(x=>x.Condition).HasConversion<string>().IsRequired();
            b.Property(x=>x.FuelType).HasConversion<string>().IsRequired();

        });
        
        modelBuilder.Entity<Manufacturer>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x=>x.Name).IsRequired();
        });
    }
}
