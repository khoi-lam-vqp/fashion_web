#!/bin/bash

# Kill any existing dotnet or FashionAp processes
echo "Stopping existing processes..."
pkill -9 dotnet
pkill -9 FashionAp

# Port cleanup check for common Mac issues (AirPlay on 5000)
echo "Checking for port conflicts..."
if lsof -Pi :5000 -sTCP:LISTEN -t >/dev/null ; then
    echo "Warning: Port 5000 is in use. On macOS, this is often AirPlay Receiver."
    echo "You might want to disable AirPlay Receiver in System Settings > General > AirDrop & Handoff if you encounter issues."
fi

# Clean build artifacts
echo "Cleaning build artifacts..."
rm -rf backend/bin backend/obj
rm -rf FashionApp.Frontend/bin FashionApp.Frontend/obj

# Build backend
echo "Building backend..."
cd backend
dotnet build
cd ..

# Build frontend
echo "Building frontend..."
cd FashionApp.Frontend
dotnet build
cd ..

echo "Cleanup and Build complete. You can now start the services."
