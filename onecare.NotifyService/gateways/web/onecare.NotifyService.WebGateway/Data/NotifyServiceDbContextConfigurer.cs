using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;

namespace onecare.NotifyService.WebGateway.Data;

/// <summary>
/// DbContext configurer for NotifyService database
/// </summary>
public static class NotifyServiceDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<NotifyServiceDbContext> builder, string connectionString)
    {
        builder.UseNpgsql(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<NotifyServiceDbContext> builder, DbConnection connection)
    {
        builder.UseNpgsql(connection);
    }
}
