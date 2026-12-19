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
            entity.HasData(new ApplicationUser
            {
                ID = 0,
                UserName = "admin_example",
                Email = "admin@example.com",
                PasswordHash = "hashed_password",
                LastUpdateDate = DateTime.UtcNow,
            });
        });
    }
}