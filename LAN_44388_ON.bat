@echo off
title NGSB - Enable LAN Access (Port 44388)

:: Auto-elevate to Administrator if not already running as Admin
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Requesting Administrator privileges...
    powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)

echo ========================================================
echo   NGSB - Turning ON LAN Access (HTTPS Port 44388)
echo ========================================================
echo.

echo [1/2] Adding HTTP.SYS URL reservation for https://*:44388/ ...
netsh http add urlacl url=https://*:44388/ user=Everyone
echo.

echo [2/2] Adding Windows Firewall inbound rule (Private profile)...
netsh advfirewall firewall delete rule name="NGSB IIS Express 44388" >nul 2>&1
netsh advfirewall firewall add rule name="NGSB IIS Express 44388" dir=in action=allow protocol=TCP localport=44388 profile=private
echo.

echo ========================================================
echo   DONE! LAN access is ON for port 44388.
echo   Make sure your project is running in Visual Studio
echo   and your Wi-Fi is set to "Private" network.
echo.
echo   Open one of these URLs on another LAN device:
powershell -NoProfile -Command "Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } | ForEach-Object { '     https://' + $_.IPAddress + ':44388' }"
echo.
echo   (Browser warning is normal for dev certs:
echo    click Advanced -^> Proceed.)
echo ========================================================
echo.
pause

