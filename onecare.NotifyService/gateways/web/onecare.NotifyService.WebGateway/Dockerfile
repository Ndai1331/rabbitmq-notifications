# Use the official .NET 9 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY bin/Release/net9.0/linux-x64/publish .

# Create directories for logs and certificates
RUN mkdir -p /app/Logs /app/certs /app/firebase

# Set proper permissions
RUN chmod 755 /app/Logs /app/certs /app/firebase

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:80/health-status || exit 1

# Run the application
ENTRYPOINT ["dotnet", "onecare.NotifyService.WebGateway.dll"]