#!/bin/bash

# Quick script to build and push onecare-notifications:latest image for Linux x64
# Usage: ./build-and-deploy.sh

VERSION="latest"
DOCKER_USERNAME="longnguyen1331"
IMAGE_NAME="onecare-notifications"
PLATFORM="linux/amd64"

echo "🚀 Building and pushing $DOCKER_USERNAME/$IMAGE_NAME:$VERSION for $PLATFORM"

# Navigate to WebGateway project
cd gateways/web/onecare.NotifyService.WebGateway

# Build and publish for Linux x64
echo "📦 Publishing NotifyService WebGateway for Linux x64..."
dotnet publish -c Release --runtime linux-x64 --self-contained false

if [ $? -ne 0 ]; then
    echo "❌ Failed to publish"
    exit 1
fi

# Build Docker image with platform specification
echo "🐳 Building Docker image for $PLATFORM..."
docker buildx build --platform $PLATFORM -t $IMAGE_NAME:$VERSION --load .

if [ $? -ne 0 ]; then
    echo "❌ Failed to build Docker image"
    exit 1
fi

# Tag for Docker Hub
echo "🏷️ Tagging image..."
docker tag $IMAGE_NAME:$VERSION $DOCKER_USERNAME/$IMAGE_NAME:$VERSION

# Push to Docker Hub
echo "🚀 Pushing to Docker Hub..."
docker push $DOCKER_USERNAME/$IMAGE_NAME:$VERSION

if [ $? -eq 0 ]; then
    echo "✅ Successfully pushed $DOCKER_USERNAME/$IMAGE_NAME:$VERSION"
    echo "🔗 https://hub.docker.com/r/$DOCKER_USERNAME/$IMAGE_NAME"
    echo "🐧 Platform: $PLATFORM"
else
    echo "❌ Failed to push image"
    exit 1
fi
