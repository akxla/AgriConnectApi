using Microsoft.EntityFrameworkCore;
using AgriConnectApi.Models;

namespace AgriConnectApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Quotation> Quotations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<SupplierInventory> SupplierInventories { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<SupplierRegionScope> SupplierRegionScopes { get; set; }


        public DbSet<AgricultureOfficer> AgricultureOfficers
            => Set<AgricultureOfficer>();
        public DbSet<AdminAuditLog> AdminAuditLogs
            => Set<AdminAuditLog>();

    
        public DbSet<Recommendation> Recommendations
    => Set<Recommendation>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<User>(entity =>
        {
            
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.Role).HasDefaultValue("Farmer");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasOne(p => p.Supplier)
                  .WithMany(u => u.Quotations)
                .HasForeignKey(q => q.SupplierID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(q => q.PricePerUnit).HasPrecision(18, 2); //  to  stop the warning of decimal for database
            entity.Property(q => q.StockQuantity).HasPrecision(13, 3); 
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Category).HasDefaultValue("Supplies");
        });

        modelBuilder.Entity<SupplierInventory>(entity =>
        {
             entity.HasKey(si => new { si.SupplierID, si.ProductID }); // for composite primary key foreign key

            entity.HasOne(si => si.Supplier)
                  .WithMany(u => u.SupplierInventoryItems)
                  .HasForeignKey(si => si.SupplierID)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(si => si.Product)
                  .WithMany(p => p.InventoryItems)
                  .HasForeignKey(si => si.ProductID)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(si => si.PricePerUnit).HasPrecision(18, 2);  //  to  stop the warning of decimal for database
            entity.Property(si => si.Free_Stock_Quantity).HasPrecision(13, 3); 
            entity.Property(si => si.Committed_Quantity).HasPrecision(13, 3); 
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasIndex(e => e.RegionName).IsUnique();
        });

        modelBuilder.Entity<SupplierRegionScope>(entity =>
        {
            entity.HasKey(rs => new { rs.SupplierID, rs.RegionID }); // for composite primary key foreign key

            entity.HasOne(rs => rs.Supplier)
                  .WithMany(u => u.SupplierRegionScopes)
                  .HasForeignKey(rs => rs.SupplierID)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rs => rs.Region)
                .WithMany(r => r.SupplierScopes)
                .HasForeignKey(rs => rs.RegionID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AdminAuditLog>()
                .HasIndex(a => a.CreatedAtUtc);
                
    }
}