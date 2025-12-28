@echo off
REM Script to start Elevate API, IdentityServer, and React frontend

REM Start Elevate API
start "Elevate API" cmd /k "cd /d "%~dp0Elevate_api\Elevate_api" && dotnet run"

REM Start Elevate IdentityServer
start "IdentityServer" cmd /k "cd /d "%~dp0Elevate_api\Elevate_IdentityServer" && dotnet run"

REM Start React frontend
start "Frontend" cmd /k "cd /d "%~dp0elevate_frontend" && npm run dev"

echo All projects are starting in separate terminals...
pause
