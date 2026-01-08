#!/bin/bash

echo "==================================="
echo "Service Provider - Quick Start"
echo "==================================="
echo ""
echo "Starting the Service Provider application..."
echo ""
echo "The application will be available at:"
echo "  - https://localhost:5002"
echo "  - http://localhost:5003"
echo ""
echo "Make sure Duende IdentityServer is running on:"
echo "  - https://localhost:5001"
echo ""
echo "Press Ctrl+C to stop the application"
echo ""
echo "==================================="
echo ""

cd ServiceProvider
dotnet run
