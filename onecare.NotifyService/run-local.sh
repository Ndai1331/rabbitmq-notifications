#!/bin/bash

# Quick script to run OneCare Notifications Service locally for development
# Usage: ./run-local.sh

echo "🚀 Running OneCare Notifications Service locally"

# Check if Docker is running
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker is not running. Please start Docker first."
    exit 1
fi

# Start RabbitMQ
echo "🐰 Starting RabbitMQ..."
docker-compose -f etc/docker-compose-rabbitmq.yml up -d

# Wait for RabbitMQ to be ready
echo "⏳ Waiting for RabbitMQ to be ready..."
sleep 10

# Check RabbitMQ health
if docker ps | grep -q "onecare-rabbitmq"; then
    echo "✅ RabbitMQ is running"
else
    echo "❌ RabbitMQ failed to start"
    exit 1
fi

# Navigate to WebGateway project
cd gateways/web/onecare.NotifyService.WebGateway

# Create necessary directories
echo "📁 Creating necessary directories..."
mkdir -p ../../../logs ../../../firebase ../../../certs

# Run the application
echo "🚀 Starting NotifyService WebGateway..."
echo "📋 Access points:"
echo "   - RabbitMQ Management UI: http://localhost:15672 (guest/guest)"
echo "   - NotifyService API: http://localhost:5000"
echo "   - Health Check: http://localhost:5000/health-status"
echo "   - Swagger UI: http://localhost:5000/swagger"
echo ""
echo "Press Ctrl+C to stop the application"

dotnet run
