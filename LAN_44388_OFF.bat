@echo off
title NGSB - Disable LAN Access (Port 44388)

:: Auto-elevate to Administrator if not already running as Admin
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Requesting Administrator privileges...
    powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)

echo ========================================================
echo   NGSB - Turning OFF LAN Access (HTTPS Port 44388)
echo ========================================================
echo.

echo [1/1] Removing Windows Firewall inbound rule...
netsh advfirewall firewall delete rule name="NGSB IIS Express 44388"
echo.

echo ========================================================
echo   DONE! LAN access is OFF for port 44388.
echo   (The https://*:44388/ URL reservation is kept so
echo    Visual Studio / IIS Express can still launch normally
echo    without Administrator privileges.)
echo ========================================================
echo.
pause

