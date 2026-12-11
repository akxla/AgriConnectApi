
using FarmerService.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Data;

public class FarmerDbContext(DbContextOptions<FarmerDbContext> options) : DbContext(options)
{
    public DbSet<Farmer> Farmers => Set<Farmer>();
    public DbSet<SupplyRequest> SupplyRequests => Set<SupplyRequest>();
    public DbSet<CropListing> CropListings => Set<CropListing>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Farmer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(30).IsRequired();
            e.Property(x => x.Address).HasMaxLength(300).IsRequired();
            e.Property(x => x.District).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<SupplyRequest>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ItemName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(18, 2);
            e.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            e.Property(x => x.DeliveryLocation).HasMaxLength(300).IsRequired();
            e.HasOne(x => x.Farmer)
                .WithMany(x => x.SupplyRequests)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.FarmerId, x.CreatedAtUtc });
        });

        modelBuilder.Entity<CropListing>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CropName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Quantity).HasPrecision(18, 2);
            e.Property(x => x.PricePerUnit).HasPrecision(18, 2);
            e.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            e.Property(x => x.Location).HasMaxLength(300).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            e.HasOne(x => x.Farmer)
                .WithMany(x => x.CropListings)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.Status, x.CreatedAtUtc });
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.QuotationId).HasMaxLength(100).IsRequired();
            e.Property(x => x.AgreedAmount).HasPrecision(18, 2);
            e.HasOne(x => x.Farmer)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.SupplyRequest)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.SupplyRequestId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.QuotationId).IsUnique();
        });
    }
}
