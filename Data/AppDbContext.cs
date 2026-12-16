using Microsoft.EntityFrameworkCore;
using AgriConnectApi.Models;

namespace AgriConnectApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    //Farmer
    public DbSet<Farmer> Farmers { get; set; }
    public DbSet<SupplyRequest> SupplyRequests { get; set; }
    public DbSet<CropListing> CropListings { get; set; }
    public DbSet<Order> Orders { get; set; }

    //Supplier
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

        //Farmer
        modelBuilder.Entity<Farmer>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.UserId).IsUnique();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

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

            entity.HasOne<AgricultureOfficer>()
                .WithMany()
                .HasForeignKey(x => x.ReviewedByOfficerId)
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

        //Supplier
       modelBuilder.Entity<Quotation>(entity =>
{
    entity.HasOne(p => p.Supplier)
        .WithMany(u => u.Quotations)
        .HasForeignKey(q => q.SupplierID)
        .OnDelete(DeleteBehavior.Cascade);

    entity.Property(q => q.PricePerUnit)
        .HasPrecision(18, 2);

    entity.Property(q => q.StockQuantity)
        .HasPrecision(13, 3);

    entity.Property(q => q.VerificationStatus)
        .HasMaxLength(20)
        .IsRequired();

    entity.Property(q => q.VerificationRemarks)
        .HasMaxLength(500);

    entity.Property(q => q.VerifiedByOfficerId)
        .IsRequired(false);

    entity.Property(q => q.VerifiedAt)
        .IsRequired(false);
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

        //Admin
        modelBuilder.Entity<AdminAuditLog>()
                .HasIndex(a => a.CreatedAtUtc);
                
    }
}