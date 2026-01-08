@echo off
echo ===================================
echo Service Provider - Quick Start
echo ===================================
echo.
echo Starting the Service Provider application...
echo.
echo The application will be available at:
echo   - https://localhost:5002
echo   - http://localhost:5003
echo.
echo IMPORTANT: Make sure Identity Provider is running!
echo   Run 'start-idp.bat' in another terminal first
echo   OR run 'start-all.bat' to start both
echo.
echo Press Ctrl+C to stop the application
echo.
echo ===================================
echo.

cd ServiceProvider
dotnet run
