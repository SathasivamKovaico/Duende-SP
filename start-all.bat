@echo off
echo ===================================
echo Starting Complete System
echo ===================================
echo.
echo This will start both:
echo   - Identity Provider (IDP) on https://localhost:5001
echo   - Service Provider (SP) on https://localhost:5002
echo.
echo Opening 2 terminal windows...
echo.

start "Identity Provider" cmd /k "cd IdentityProvider && echo Starting IDP on https://localhost:5001... && echo. && dotnet run"

timeout /t 5 /nobreak > nul

start "Service Provider" cmd /k "cd ServiceProvider && echo Starting SP on https://localhost:5002... && echo. && dotnet run"

echo.
echo ===================================
echo Both servers are starting...
echo ===================================
echo.
echo IDP: https://localhost:5001
echo SP:  https://localhost:5002
echo.
echo To test:
echo 1. Open browser to https://localhost:5002
echo 2. Click Login
echo 3. Use credentials: alice/alice or bob/bob
echo.
echo Press any key to close this window...
pause > nul
