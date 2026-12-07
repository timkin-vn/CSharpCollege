@echo off
setlocal
set "SCRIPT_DIR=%~dp0"
set "PSQL_EXE="

if exist "%ProgramFiles%\PostgreSQL\16\bin\psql.exe" set "PSQL_EXE=%ProgramFiles%\PostgreSQL\16\bin\psql.exe"
if not defined PSQL_EXE (
  for /f "delims=" %%P in ('where psql 2^>nul') do if not defined PSQL_EXE set "PSQL_EXE=%%P"
)

if not defined PSQL_EXE (
  echo ERROR: psql.exe not found. Install PostgreSQL command-line tools or add psql to PATH.
  echo Expected default path: %%ProgramFiles%%\PostgreSQL\16\bin\psql.exe
  exit /b 2
)

echo Using: "%PSQL_EXE%"
echo Target database: FifteenGame.2.Dev.24.3.24.4
 echo PostgreSQL user: postgres
 echo Enter the postgres password when psql asks. The password is not stored in this BAT file.

"%PSQL_EXE%" --host=localhost --port=5432 --username=postgres --dbname=postgres --password --no-psqlrc --set=ON_ERROR_STOP=1 --file="%SCRIPT_DIR%setup_database.sql"
if errorlevel 1 (
  echo.
  echo ERROR: Database setup failed. Read the PostgreSQL error above.
  exit /b 1
)

echo.
echo Setup finished. Run verify_database.sql to inspect the result.
exit /b 0
