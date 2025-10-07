# Use the official .NET 9 runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["gateways/web/onecare.NotifyService.WebGateway/onecare.NotifyService.WebGateway.csproj", "gateways/web/onecare.NotifyService.WebGateway/"]
COPY ["common.props", "gateways/web/onecare.NotifyService.WebGateway/../"]

# Restore dependencies
RUN dotnet restore "gateways/web/onecare.NotifyService.WebGateway/onecare.NotifyService.WebGateway.csproj"

# Copy source code
COPY . .

# Build the application
WORKDIR "/src/gateways/web/onecare.NotifyService.WebGateway"
RUN dotnet build "onecare.NotifyService.WebGateway.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "onecare.NotifyService.WebGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage/image
FROM base AS final
WORKDIR /app

# Copy published application
COPY --from=publish /app/publish .

# Create directories for logs and certificates
RUN mkdir -p /app/Logs /app/certs /app/firebase

# Set proper permissions
RUN chmod 755 /app/Logs /app/certs /app/firebase

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:80/health-status || exit 1

# Run the application
ENTRYPOINT ["dotnet", "onecare.NotifyService.WebGateway.dll"]
