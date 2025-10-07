using System;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.AspNetCore.Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using Volo.Abp.Studio.Client.AspNetCore;
using Volo.Abp.Swashbuckle;
using onecare.NotifyService.NotificationService.HealthChecks;
using onecare.NotifyService.NotificationService.Services;
using onecare.NotifyService.NotificationService.Models.Events;
using onecare.NotifyService.NotificationService.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.RabbitMq;

namespace onecare.NotifyService.NotificationService;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpStudioClientAspNetCoreModule),
    typeof(AbpEventBusRabbitMqModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class NotifyServiceNotificationServiceModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        ConfigureCors(context, configuration);
        ConfigureSwagger(context, configuration);
        ConfigureHealthChecks(context);
        ConfigureNotificationServices(context);
        ConfigureDatabase(context, configuration);
        ConfigureEventBus(context, configuration);
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();
        app.UseAbpClaimsMap();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseAbpSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "NotificationService API");
            options.DocExpansion(DocExpansion.None);
            options.DefaultModelsExpandDepth(-1);
            options.DefaultModelRendering(ModelRendering.Model);
        });
        app.UseAbpSerilogEnrichers();
        app.UseAuditing();
        app.UseUnitOfWork();
        app.UseConfiguredEndpoints();
        app.UseHealthChecks("/health-status");
    }

    private void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(
                        configuration["App:CorsOrigins"]
                            .Split(",", StringSplitOptions.RemoveEmptyEntries)
                            .Select(o => o.RemovePostFix("/"))
                            .ToArray()
                    )
                    .WithAbpExposedHeaders()
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    private void ConfigureSwagger(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddAbpSwaggerGen(
            options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "NotificationService API", Version = "v1" });
                options.DocInclusionPredicate((docName, description) => true);
                options.CustomSchemaIds(type => type.FullName);
            }
        );
    }

    private void ConfigureHealthChecks(ServiceConfigurationContext context)
    {
        context.Services.AddHealthChecks()
            .AddNpgSql(
                connectionString: context.Services.GetConfiguration().GetConnectionString("Default"),
                name: "NotificationService-Database",
                failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
                tags: new string[] { "ready" }
            );
    }

    private void ConfigureNotificationServices(ServiceConfigurationContext context)
    {
        // Register notification services
        context.Services.AddTransient<IFirebaseNotificationService, FirebaseNotificationService>();
        context.Services.AddTransient<IUserDeviceService, UserDeviceService>();
        context.Services.AddTransient<IFcmBatchJobService, FcmBatchJobService>();
        context.Services.AddTransient<IDeliveryLogService, DeliveryLogService>();
        context.Services.AddTransient<NotificationEventHandler>();
    }

    private void ConfigureDatabase(ServiceConfigurationContext context, IConfiguration configuration)
    {
        // Configure NotifyService database (DB B) - ABP DbContext
        context.Services.AddAbpDbContext<NotifyServiceDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });

        // Pre-configure NotifyService database connection
        context.Services.PreConfigure<AbpDbContextOptions>(options =>
        {
            options.Configure(dbContextConfigurationContext =>
            {
                if (dbContextConfigurationContext.ExistingConnection != null)
                {
                    NotifyServiceDbContextConfigurer.Configure(dbContextConfigurationContext.DbContextOptions, dbContextConfigurationContext.ExistingConnection);
                }
                else
                {
                    NotifyServiceDbContextConfigurer.Configure(dbContextConfigurationContext.DbContextOptions, configuration.GetConnectionString("Default"));
                }
            });
        });

        // Configure OneCare Core read-only database (DB A) - Standard EF DbContext
        context.Services.AddDbContext<CoreReadDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("OneCareCore"));
        });
    }

    private void ConfigureEventBus(ServiceConfigurationContext context, IConfiguration configuration)
    {
        // Configure ABP Event Inbox for idempotent processing
        Configure<AbpDistributedEventBusOptions>(options =>
        {
            // Enable Inbox for idempotent event processing
            options.Inboxes.Configure(inbox =>
            {
                inbox.DatabaseName = "NotifyService"; // Database name for inbox table
            });
        });

        // Configure RabbitMQ Event Bus - ABP handles connection automatically
        Configure<AbpRabbitMqEventBusOptions>(options =>
        {
            options.ClientName = configuration["RabbitMQ:EventBus:ClientName"] ?? "NotifyService_NotificationService";
            options.ExchangeName = configuration["RabbitMQ:EventBus:ExchangeName"] ?? "NotifyService";
            options.ExchangeType = configuration["RabbitMQ:EventBus:ExchangeType"] ?? "direct";
            options.PrefetchCount = ushort.Parse(configuration["RabbitMQ:EventBus:PrefetchCount"] ?? "100");
        });
    }

    public override async Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
    {
        await base.OnApplicationInitializationAsync(context);
        
        // ABP Event Inbox will automatically handle event subscriptions
        // No manual subscription needed - ABP discovers IDistributedEventHandler<T> implementations
    }
}
