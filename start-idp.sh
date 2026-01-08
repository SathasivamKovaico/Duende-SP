#!/bin/bash

echo "==================================="
echo "Identity Provider - Quick Start"
echo "==================================="
echo ""
echo "Starting Duende IdentityServer..."
echo ""
echo "The Identity Provider will be available at:"
echo "  - https://localhost:5001"
echo "  - http://localhost:5000"
echo ""
echo "Test Users:"
echo "  - alice / alice"
echo "  - bob / bob"
echo ""
echo "Press Ctrl+C to stop the server"
echo ""
echo "==================================="
echo ""

cd IdentityProvider
dotnet run
