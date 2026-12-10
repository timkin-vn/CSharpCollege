@echo off
REM Запуск GUI (не классовой библиотеки Core)
cd /d "%~dp0"
dotnet run --project AlarmClock.App
pause
