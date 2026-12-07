<#
  Создаёт и заполняет все базы PostgreSQL, нужные проектам курса.

  Запуск (из любой папки):
    powershell -ExecutionPolicy Bypass -File .\Database\setup-databases.ps1
    powershell -ExecutionPolicy Bypass -File .\Database\setup-databases.ps1 -Password МойПароль -UpdateConfigs

  -Password       пароль пользователя postgres (по умолчанию Qwerty123, как в проектах)
  -UpdateConfigs  заменить пароль в строках подключения всех проектов на -Password
#>
param(
    [string]$Password = "Qwerty123",
    [string]$User = "postgres",
    [string]$PgHost = "localhost",
    [int]$Port = 5432,
    [string]$PgBin = "",
    [switch]$UpdateConfigs
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot      # папка CSharpCollege-Master
$dbDir = $PSScriptRoot

# --- psql.exe ---
if (-not $PgBin) {
    $cmd = Get-Command psql.exe -ErrorAction SilentlyContinue
    if ($cmd) { $PgBin = Split-Path $cmd.Source }
    else {
        $found = Get-ChildItem "$env:ProgramFiles\PostgreSQL\*\bin\psql.exe" -ErrorAction SilentlyContinue |
                 Sort-Object { [int]($_.Directory.Parent.Name -replace '\D', '') } -Descending |
                 Select-Object -First 1
        if (-not $found) { throw "psql.exe не найден. Установите PostgreSQL или укажите -PgBin 'C:\Program Files\PostgreSQL\18\bin'" }
        $PgBin = $found.DirectoryName
    }
}
$psql = Join-Path $PgBin "psql.exe"
Write-Host "psql: $psql"

$env:PGPASSWORD = $Password
$env:PGCLIENTENCODING = "UTF8"

function Invoke-Psql([string]$db, [string[]]$extra) {
    $out = & $psql -h $PgHost -p $Port -U $User -d $db -v ON_ERROR_STOP=1 -X -q @extra 2>&1
    if ($LASTEXITCODE -ne 0) { throw "psql ($db): $out" }
    return $out
}

function Ensure-Database([string]$name) {
    $exists = Invoke-Psql "postgres" @("-tAc", "SELECT 1 FROM pg_database WHERE datname = '$name'")
    if ("$exists".Trim() -eq "1") { Write-Host "  база '$name' уже есть" }
    else {
        # SQL через stdin: Windows PowerShell 5.1 теряет кавычки "..." в аргументах psql.exe
        $out = "CREATE DATABASE `"$name`" ENCODING 'UTF8';" | & $psql -h $PgHost -p $Port -U $User -d postgres -v ON_ERROR_STOP=1 -X -q 2>&1
        if ($LASTEXITCODE -ne 0) { throw "psql (postgres): $out" }
        Write-Host "  база '$name' создана" -ForegroundColor Green
    }
}

# Проверка подключения
try { Invoke-Psql "postgres" @("-tAc", "SELECT version()") | Out-Null }
catch {
    Write-Host "Не удалось подключиться к PostgreSQL ($User@${PgHost}:$Port)." -ForegroundColor Red
    Write-Host "Проверьте, что служба postgresql запущена и пароль верный (-Password ...)." -ForegroundColor Red
    throw
}

$fifteenAdo = Join-Path $dbDir "fifteen-ado-schema.sql"
$lightsOutAdo = Join-Path $root "Projects.24.3.24.4\9. Game DB\ADO.NET\LightsOutGame\Database\schema.sql"
$ticTacToe = Join-Path $dbDir "tictactoe-schema.sql"

# База -> SQL-скрипт схемы. Пустой скрипт: таблицы создаст Entity Framework по миграциям
# при первом запуске программы, сервера или тестов.
$databases = [ordered]@{
    "LightsOutGame.1.Dev.24.3.24.4"  = $lightsOutAdo   # 9. Game DB / ADO.NET / LightsOutGame
    "LightsOutGame.2.Dev.24.3.24.4"  = ""              # 9. Game DB / EF / LightsOutGame и 10. сервер LightsOutGame
    "FifteenGame.1.Dev.24.1.24.2.25.1" = $fifteenAdo   # 9. Game DB / ADO.NET / FifteenGame (группа 24.1)
    "FifteenGame.2.Dev.24.1.24.2.25.1" = ""            # 9. EF и 10. сервер FifteenGame (группа 24.1)
    "FifteenGame.1.Dev.24.3.24.4"    = $fifteenAdo     # 9. Game DB / ADO.NET / FifteenGame (группа 24.3)
    "FifteenGame.2.Dev.24.3.24.4"    = ""              # 9. EF и 10. сервер FifteenGame (группа 24.3)
    "TicTacToe"                      = $ticTacToe      # 9. Game DB / Tic-Tac-ToeBD (группа 24.3)
}

foreach ($db in $databases.Keys) {
    Write-Host "`n$db"
    Ensure-Database $db
    $script = $databases[$db]
    if ($script) {
        Invoke-Psql $db @("-f", $script) | Out-Null
        Write-Host "  таблицы и начальные данные готовы"
    }
    else {
        Write-Host "  таблицы создаст EF при первом запуске (миграции)"
    }
}

if ($UpdateConfigs) {
    Write-Host "`nОбновление пароля в строках подключения"
    $files = Get-ChildItem $root -Recurse -Include *.config, GameRepository.cs -File |
             Where-Object { $_.FullName -notmatch '\\(bin|obj|packages)\\' }
    foreach ($f in $files) {
        $text = [IO.File]::ReadAllText($f.FullName)
        $new = [regex]::Replace($text, '(Server=localhost;Port=5432;Database=[^;"]+;User Id=postgres;Password=)[^;"]*', "`${1}$Password")
        $new = [regex]::Replace($new, '(Username=postgres;Password=)[^;"]*(;Database=TicTacToe)', "`${1}$Password`${2}")
        if ($new -ne $text) {
            [IO.File]::WriteAllText($f.FullName, $new, (New-Object Text.UTF8Encoding($true)))
            Write-Host "  $($f.FullName.Substring($root.Length + 1))"
        }
    }
}

Write-Host "`nГотово." -ForegroundColor Green
