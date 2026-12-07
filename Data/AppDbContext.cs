using Microsoft.EntityFrameworkCore;
using AgriConnectApi.Models;

namespace AgriConnectApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Quotation> Quotations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<SupplierInventory> SupplierInventories { get; set; }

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
                .OnDelete(DeleteBehavior.Restrict);
    

        });

        modelBuilder.Entity<Product>(entity =>
        {
            
        });

        modelBuilder.Entity<SupplierInventory>(entity =>
        {
            
        });
    }
}