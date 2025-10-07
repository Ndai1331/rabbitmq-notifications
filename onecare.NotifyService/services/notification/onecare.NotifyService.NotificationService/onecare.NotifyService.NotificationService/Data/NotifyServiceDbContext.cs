using Microsoft.EntityFrameworkCore;
using onecare.NotifyService.WebGateway.Data.Entities;
using Volo.Abp.EntityFrameworkCore;

namespace onecare.NotifyService.WebGateway.Data;

/// <summary>
/// DbContext for NotifyService database (DB B)
/// </summary>
public class NotifyServiceDbContext : AbpDbContext<NotifyServiceDbContext>
{
    public NotifyServiceDbContext(DbContextOptions<NotifyServiceDbContext> options) : base(options)
    {
    }

    // Note: ABP Event Inbox automatically creates AbpInboxEvents table
    // No need to manually define InboxMessage DbSet

    /// <summary>
    /// Delivery logs for tracking notifications
    /// </summary>
    public DbSet<DeliveryLog> DeliveryLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Note: ABP Event Inbox automatically configures AbpInboxEvents table
        // No need to manually configure InboxMessage entity

        // Configure DeliveryLog entity
        modelBuilder.Entity<DeliveryLog>(entity =>
        {
            entity.ToTable("DeliveryLogs");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.FcmToken)
                .IsRequired()
                .HasMaxLength(500);
                
            entity.Property(e => e.DeviceId)
                .HasMaxLength(100);
                
            entity.Property(e => e.EventType)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
                
            entity.Property(e => e.Body)
                .IsRequired()
                .HasMaxLength(500);
                
            entity.Property(e => e.FcmMessageId)
                .HasMaxLength(100);
                
            entity.Property(e => e.FcmStatus)
                .HasMaxLength(50);
                
            entity.Property(e => e.ErrorMessage)
                .HasMaxLength(1000);
                
            entity.Property(e => e.ErrorCode)
                .HasMaxLength(50);
                
            entity.Property(e => e.BackgroundJobId)
                .HasMaxLength(100);

            // Indexes for performance
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_DeliveryLogs_UserId");
                
            entity.HasIndex(e => e.FcmToken)
                .HasDatabaseName("IX_DeliveryLogs_FcmToken");
                
            entity.HasIndex(e => e.Status)
                .HasDatabaseName("IX_DeliveryLogs_Status");
                
            entity.HasIndex(e => e.EventType)
                .HasDatabaseName("IX_DeliveryLogs_EventType");
                
            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_DeliveryLogs_CreatedAt");
                
            entity.HasIndex(e => e.InboxMessageId)
                .HasDatabaseName("IX_DeliveryLogs_InboxMessageId");
                
            entity.HasIndex(e => e.BackgroundJobId)
                .HasDatabaseName("IX_DeliveryLogs_BackgroundJobId");

            // Note: InboxMessageId references ABP's AbpInboxEvents.Id
            // ABP handles this relationship automatically
        });
    }
}
