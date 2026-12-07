@echo off
setlocal
set /p REPOSITORY_ROOT=Enter the full path to the folder containing "9. Game DB" and "10. Game Client-Server": 
if not defined REPOSITORY_ROOT (
  echo ERROR: Repository root was not entered.
  exit /b 2
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0apply_postgresql_ready.ps1" -RepositoryRoot "%REPOSITORY_ROOT%"
if errorlevel 1 (
  echo.
  echo ERROR: Overlay was not applied.
  pause
  exit /b 1
)
echo.
echo Overlay applied successfully.
pause
