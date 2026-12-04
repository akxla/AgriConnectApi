
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Data
{
    public class AdminDbContext : DbContext
    {
        public AdminDbContext(DbContextOptions<AdminDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminAuditLog> AdminAuditLogs
            => Set<AdminAuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AdminAuditLog>()
                .HasIndex(a => a.CreatedAtUtc);
        }
    }
}
