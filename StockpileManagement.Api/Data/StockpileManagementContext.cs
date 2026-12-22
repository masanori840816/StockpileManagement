using Microsoft.EntityFrameworkCore;
using StockpileManagement.Api.AppUsers.Entities;

namespace StockpileManagement.Api.Data;

public class StockpileManagementContext(DbContextOptions<StockpileManagementContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasKey(e => e.ID);
            entity.Property(e => e.UserName).HasColumnType("citext").IsRequired();
            entity.HasIndex(e => e.UserName).IsUnique();
            entity.Property(e => e.Email).HasColumnType("citext").IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PasswordHash).IsRequired();
            // TODO: After adding one or more users, 
            //      delete this default admin user seeding for security reasons.
            entity.HasData(new ApplicationUser
            {
                // To avoid conflicts with auto-generated IDs
                ID = -1,
                UserName = "admin_example",
                Email = "admin@example.com",
                // password: admin_example
                PasswordHash = "AQAAAAIAAYagAAAAEDE21OGBBVO54eeSK012A4kIZzaTR2nlhLqWSsmJGpuIl7GED+SHbQ7V3A98gCL3Ug==",
                LastUpdateDate = DateTime.Parse("2024-06-06T00:00:00Z").ToUniversalTime(),
            });
        });
    }
}
