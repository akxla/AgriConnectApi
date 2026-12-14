using Microsoft.EntityFrameworkCore;
using AgriConnectApi.Models;

namespace AgriConnectApi.Data;

public class FarmerDbContext(DbContextOptions<FarmerDbContext> options) : DbContext(options)
{
    public DbSet<Farmer> Farmers { get; set; }
    public DbSet<SupplyRequest> SupplyRequests { get; set; }
    public DbSet<CropListing> CropListings { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Farmer>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.FullName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(256)
                .IsRequired();

            entity.HasIndex(x => x.Email).IsUnique();

            entity.Property(x => x.PasswordHash)
                .IsRequired();

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Address)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(x => x.District)
                .HasMaxLength(100)
                .IsRequired();
        });

        modelBuilder.Entity<SupplyRequest>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ItemName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasPrecision(18, 2);

            entity.Property(x => x.Unit)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.DeliveryLocation)
                .HasMaxLength(300)
                .IsRequired();

            entity.HasOne(x => x.Farmer)
                .WithMany(x => x.SupplyRequests)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.FarmerId, x.CreatedAtUtc });
        });

        modelBuilder.Entity<CropListing>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CropName)
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(x => x.Quantity)
                .HasPrecision(18, 2);

            entity.Property(x => x.PricePerUnit)
                .HasPrecision(18, 2);

            entity.Property(x => x.Unit)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Location)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(1000);

            entity.HasOne(x => x.Farmer)
                .WithMany(x => x.CropListings)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.Status, x.CreatedAtUtc });
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.QuotationId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.AgreedAmount)
                .HasPrecision(18, 2);

            entity.HasOne(x => x.Farmer)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SupplyRequest)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.SupplyRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.QuotationId).IsUnique();
        });
    }
}