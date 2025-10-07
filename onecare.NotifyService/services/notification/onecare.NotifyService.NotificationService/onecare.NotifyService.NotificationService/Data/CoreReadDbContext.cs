using Microsoft.EntityFrameworkCore;
using onecare.NotifyService.WebGateway.Data.Entities;

namespace onecare.NotifyService.WebGateway.Data;

/// <summary>
/// Read-only DbContext for OneCare Core database (DB A)
/// </summary>
public class CoreReadDbContext : DbContext
{
    public CoreReadDbContext(DbContextOptions<CoreReadDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// AppUserDevices from OneCare Core
    /// </summary>
    public DbSet<AppUserDevice> AppUserDevices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure AppUserDevice entity
        modelBuilder.Entity<AppUserDevice>(entity =>
        {
            entity.ToTable("AppUserDevices");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.UserId)
                .IsRequired();
                
            entity.Property(e => e.DeviceId)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.FcmToken)
                .IsRequired()
                .HasMaxLength(500);
                
            entity.Property(e => e.DeviceType)
                .IsRequired()
                .HasMaxLength(50);
                
            entity.Property(e => e.DeviceName)
                .HasMaxLength(100);
                
            entity.Property(e => e.AppVersion)
                .HasMaxLength(20);
                
            entity.Property(e => e.OsVersion)
                .HasMaxLength(20);
                
            entity.Property(e => e.Platform)
                .HasMaxLength(20);
                
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(50);
                
            entity.Property(e => e.Model)
                .HasMaxLength(50);

            // Indexes for performance
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_AppUserDevices_UserId");
                
            entity.HasIndex(e => e.FcmToken)
                .HasDatabaseName("IX_AppUserDevices_FcmToken");
                
            entity.HasIndex(e => new { e.UserId, e.IsActive })
                .HasDatabaseName("IX_AppUserDevices_UserId_IsActive");
        });

        // Configure as read-only
        modelBuilder.Entity<AppUserDevice>()
            .HasQueryFilter(e => e.IsActive);
    }
}
