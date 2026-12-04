@echo off
title Campus Events
cd /d "%~dp0src\CampusEvents"

echo Starting Campus Events...
echo The site will open in the browser. Keep this window open while you use it.
echo.

start "" cmd /c "timeout /t 15 /nobreak >nul && start http://localhost:5080"
dotnet run --urls http://localhost:5080
pause
