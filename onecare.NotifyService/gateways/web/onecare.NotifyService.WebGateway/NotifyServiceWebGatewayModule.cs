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
using Yarp.ReverseProxy.Configuration;
using onecare.NotifyService.WebGateway.HealthChecks;
using onecare.NotifyService.WebGateway.Services;
using onecare.NotifyService.WebGateway.Models.Events;
using onecare.NotifyService.WebGateway.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EventBus.Distributed;
using Volo.Abp.EventBus.RabbitMq;

namespace onecare.NotifyService.WebGateway;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpAspNetCoreMvcModule),
    typeof(AbpStudioClientAspNetCoreModule),
    typeof(AbpEventBusRabbitMqModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class NotifyServiceWebGatewayModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        ConfigureCors(context, configuration);
        ConfigureSwagger(context, configuration);
        ConfigureYarp(context, configuration);
        ConfigureHealthChecks(context);
        ConfigureNotificationServices(context);
        ConfigureRabbitMQServices(context);
        ConfigureDatabase(context, configuration);
        ConfigureEventBus(context, configuration);
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();
        var configuration = context.GetConfiguration();
        var proxyConfig = app.ApplicationServices.GetRequiredService<IProxyConfigProvider>().GetConfig();
        var healthCheckUrl = configuration["App:HealthCheckUrl"];
        if (string.IsNullOrEmpty(healthCheckUrl))
        {
            healthCheckUrl = "/health-status";
        }

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();
        app.MapAbpStaticAssets();
        app.UseAbpStudioLink();
        app.UseCors();
        app.UseAuthorization();
        
        if (IsSwaggerEnabled(configuration))
        {
            app.UseSwagger();
            app.UseAbpSwaggerUI(options => { ConfigureSwaggerUI(proxyConfig, options, configuration); });
            app.UseRewriter(CreateSwaggerRewriteOptions());
        }
        
        app.UseHealthChecksUI(options => 
        { 
            options.UIPath = "/health-ui"; 
            options.ApiPath = "/health-api"; 
        });

        app.UseAbpSerilogEnrichers();
        app.UseEndpoints(endpoints =>
            {
                endpoints.MapReverseProxy();
                endpoints.MapHealthChecks(healthCheckUrl, new HealthCheckOptions
                {
                    Predicate = _ => true,
                    ResponseWriter = async (context, report) =>
                    {
                        context.Response.ContentType = "application/json; charset=utf-8";
                        var result = JsonSerializer.Serialize(new
                        {
                            status = report.Status.ToString(),
                            checks = report.Entries.Select(e => new
                            {
                                name = e.Key,
                                status = e.Value.Status.ToString(),
                                description = e.Value.Description ?? "No description",
                                data = e.Value.Data
                            }),
                            totalDuration = report.TotalDuration.ToString()
                        });

                        await context.Response.WriteAsync(result);
                    }
                });
            }
        );
    }

    private void ConfigureYarp(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddReverseProxy()
            .LoadFromConfig(configuration.GetSection("ReverseProxy"))
            .AddConfigFilter<WebGatewayConfigFilter>();
    }

    private void ConfigureHealthChecks(ServiceConfigurationContext context)
    {
        context.Services.AddWebGatewayHealthChecks();
    }

    private void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        var corsOrigins = configuration["App:CorsOrigins"];
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                if (!corsOrigins.IsNullOrEmpty())
                {
                    builder
                        .WithOrigins(
                            corsOrigins!
                                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                .Select(o => o.RemovePostFix("/"))
                                .ToArray()
                        )
                        .WithAbpExposedHeaders()
                        .SetIsOriginAllowedToAllowWildcardSubdomains()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                }
            });
        });
    }

    private static bool IsSwaggerEnabled(IConfiguration configuration)
    {
        return bool.Parse(configuration["Swagger:IsEnabled"] ?? "true");
    }

    private void ConfigureSwagger(ServiceConfigurationContext context, IConfiguration configuration)
    {
        if (IsSwaggerEnabled(configuration))
        {
            context.Services.AddAbpSwaggerGen();
        }
    }

    private static void ConfigureSwaggerUI(
        IProxyConfig proxyConfig,
        SwaggerUIOptions options,
        IConfiguration configuration)
    {
        // Only show WebGateway API since we removed other services
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "NotifyService WebGateway API");
        
        // Remove OAuth configuration since we don't need authentication
        // options.OAuthClientId(configuration["AuthServer:SwaggerClientId"]);
        // options.OAuthScopes(...);
    }
    
    private static RewriteOptions CreateSwaggerRewriteOptions()
    {
        var rewriteOptions = new RewriteOptions();
        rewriteOptions.AddRedirect("^(|\\|\\s+)$", "/swagger"); // Regex for "/" and "" (whitespace)
        return rewriteOptions;
    }

    private void ConfigureNotificationServices(ServiceConfigurationContext context)
    {
        // Register Firebase notification service
        context.Services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();
    }

    private void ConfigureRabbitMQServices(ServiceConfigurationContext context)
    {
        // Register services for ABP Event Inbox pattern
        context.Services.AddScoped<IUserDeviceService, UserDeviceService>();
        context.Services.AddScoped<IFcmBatchJobService, FcmBatchJobService>();
        context.Services.AddScoped<IDeliveryLogService, DeliveryLogService>();
        
        // Register notification event handler (ABP will auto-discover via IDistributedEventHandler<T>)
        context.Services.AddTransient<NotificationEventHandler>();
    }

    private void ConfigureDatabase(ServiceConfigurationContext context, IConfiguration configuration)
    {
        // Configure NotifyService database (DB B)
        context.Services.AddAbpDbContext<NotifyServiceDbContext>(options =>
        {
            options.AddDefaultRepositories(includeAllEntities: true);
        });
        
        Configure<AbpDbContextOptions>(options =>
        {
            /* The main point to change your DBMS.
             * See also onecareDbContextFactory for EF Core tooling. */
            options.UseNpgsql();
        });

        // Configure OneCare Core read-only database (DB A)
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
            options.ClientName = configuration["RabbitMQ:EventBus:ClientName"] ?? "NotifyService_WebGateway";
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