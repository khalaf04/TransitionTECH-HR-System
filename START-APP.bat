@echo off
echo ========================================
echo TransitionTECH HR System - Quick Start
echo ========================================
echo.

echo Starting Backend API...
start "Backend API" cmd /k "cd backend\TransitionTECH.Api && dotnet run"

echo Waiting for backend to start...
timeout /t 5 /nobreak > nul

echo Starting Frontend...
start "Frontend" cmd /k "cd frontend && npm run dev"

echo.
echo ========================================
echo Application is starting!
echo ========================================
echo.
echo Backend API: http://localhost:5000
echo Frontend:    http://localhost:5173
echo.
echo Login with:
echo   Username: hradmin
echo   Password: Admin@123
echo.
echo Press any key to open browser...
pause > nul

start http://localhost:5173

echo.
echo To stop the application, close both terminal windows.
echo.
