[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$PostgresBin,
    [string]$ClientBin = $PostgresBin,
    [string]$StateDirectory = (Join-Path $env:LOCALAPPDATA 'FifteenGame\PostgreSQL'),
    [string]$MSBuild = 'MSBuild.exe'
)

$ErrorActionPreference = 'Stop'
$port = 55432
$hostName = '127.0.0.1'
$admin = 'fifteen_admin'
$appUser = 'fifteen_dev'
$databases = @('fifteen_ado', 'fifteen_ef', 'fifteen_server',
               'fifteen_ado_test', 'fifteen_ef_test', 'fifteen_server_test')
$bin = (Resolve-Path -LiteralPath $PostgresBin).Path
$psql = Join-Path (Resolve-Path -LiteralPath $ClientBin).Path 'psql.exe'
$pgctl = Join-Path $bin 'pg_ctl.exe'
$initdb = Join-Path $bin 'initdb.exe'
foreach ($exe in @($psql, $pgctl, $initdb)) {
    if (!(Test-Path -LiteralPath $exe -PathType Leaf)) { throw "Missing PostgreSQL utility: $exe" }
}

function Assert-Exit([string]$operation) {
    if ($LASTEXITCODE -ne 0) { throw "$operation failed (exit code $LASTEXITCODE)." }
}
function New-LocalPassword {
    $bytes = New-Object byte[] 24
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    return [BitConverter]::ToString($bytes).Replace('-', '').ToLowerInvariant()
}

$null = New-Item -ItemType Directory -Force -Path $StateDirectory
$StateDirectory = (Resolve-Path -LiteralPath $StateDirectory).Path
$data = Join-Path $StateDirectory 'data'
$log = Join-Path $StateDirectory 'postgresql.log'
$passDirectory = Join-Path $env:APPDATA 'postgresql'
$null = New-Item -ItemType Directory -Force -Path $passDirectory
$passFile = Join-Path $passDirectory 'pgpass.conf'
$encoding = New-Object System.Text.UTF8Encoding($false)
$adminKey = "$($hostName):$($port):*:$($admin):"
$appKey = "$($hostName):$($port):*:$($appUser):"

if (!(Test-Path -LiteralPath (Join-Path $data 'PG_VERSION'))) {
    $adminPassword = New-LocalPassword
    $passwordFile = Join-Path $StateDirectory ('init-' + [Guid]::NewGuid().ToString('N') + '.tmp')
    try {
        [IO.File]::WriteAllText($passwordFile, $adminPassword + [Environment]::NewLine, $encoding)
        & $initdb -D $data -U $admin -A scram-sha-256 "--pwfile=$passwordFile" --encoding=UTF8 --locale=C
        Assert-Exit 'initdb'
    } finally {
        if (Test-Path -LiteralPath $passwordFile) { Remove-Item -LiteralPath $passwordFile }
    }
    $settings = Join-Path $data 'postgresql.conf'
    [IO.File]::AppendAllText($settings, [Environment]::NewLine + "listen_addresses = '$hostName'" +
        [Environment]::NewLine + "port = $port" + [Environment]::NewLine, $encoding)
    $existing = if (Test-Path -LiteralPath $passFile) { [IO.File]::ReadAllLines($passFile) } else { @() }
    $existing = @($existing | Where-Object { !$_.StartsWith($adminKey) -and !$_.StartsWith($appKey) })
    [IO.File]::WriteAllLines($passFile, [string[]]($existing + ($adminKey + $adminPassword)), $encoding)
}

$env:PGPASSFILE = $passFile
& $pgctl status -D $data | Out-Null
if ($LASTEXITCODE -ne 0) {
    & $pgctl start -D $data -l $log -w
    Assert-Exit 'pg_ctl start'
}

$credential = [IO.File]::ReadAllLines($passFile) | Where-Object { $_.StartsWith($appKey) } | Select-Object -First 1
if (!$credential) {
    $appPassword = New-LocalPassword
    $roleExists = & $psql -X -w -At -v ON_ERROR_STOP=1 -h $hostName -p $port -U $admin -d postgres -c "SELECT 1 FROM pg_roles WHERE rolname = '$appUser'"
    Assert-Exit 'Check PostgreSQL application role'
    $action = if ($roleExists -eq '1') { 'ALTER' } else { 'CREATE' }
    "$action ROLE $appUser LOGIN PASSWORD '$appPassword';" |
        & $psql -X -w -v ON_ERROR_STOP=1 -h $hostName -p $port -U $admin -d postgres -f -
    Assert-Exit 'Configure PostgreSQL application role'
    [IO.File]::AppendAllText($passFile, $appKey + $appPassword + [Environment]::NewLine, $encoding)
}
foreach ($database in $databases) {
    $result = & $psql -X -w -At -v ON_ERROR_STOP=1 -h $hostName -p $port -U $admin -d postgres -c "SELECT 1 FROM pg_database WHERE datname = '$database'"
    Assert-Exit "Check database $database"
    if ($result -ne '1') {
        & $psql -X -w -v ON_ERROR_STOP=1 -h $hostName -p $port -U $admin -d postgres -c "CREATE DATABASE $database OWNER $appUser"
        Assert-Exit "Create database $database"
    }
}

$assignments = Split-Path $PSScriptRoot -Parent
$ef = Join-Path $assignments '9. Game DB\EF\FifteenGame'
& $MSBuild (Join-Path $ef 'FifteenGame.sln') /restore /p:RestorePackagesConfig=true /p:Configuration=Release /verbosity:minimal /nr:false
Assert-Exit 'Build EF migration assembly'
$migrate = Join-Path $ef 'packages\EntityFramework.6.5.2\tools\net45\any\ef6.exe'
$startup = Join-Path $ef 'FifteenGame.Wpf\bin\Release'
$assembly = Join-Path $startup 'FifteenGame.DataAccess.EF.dll'
$config = Join-Path $startup 'FifteenGame.Wpf.exe.config'
foreach ($database in $databases) {
    $connection = "Host=$hostName;Port=$port;Database=$database;Username=$appUser"
    & $migrate database update --assembly $assembly --config $config --connection-string $connection --connection-provider Npgsql --no-color
    Assert-Exit "Apply EF6 migrations to $database"
}
Write-Output "Ready on $($hostName):$port — $($databases -join ', ')"
