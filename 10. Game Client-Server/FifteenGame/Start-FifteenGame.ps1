$ErrorActionPreference = 'Stop'

function Test-LocalPort([int]$Port) {
    $connection = [System.Net.Sockets.TcpClient]::new()
    try {
        $connection.Connect('127.0.0.1', $Port)
        return $true
    } catch [System.Net.Sockets.SocketException] {
        return $false
    } finally {
        $connection.Dispose()
    }
}

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -products '*' -prerelease -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' |
    Select-Object -First 1
if (!$msbuild) { throw 'MSBuild was not found. Install the Visual Studio ASP.NET and .NET desktop workloads.' }

$sourceConfig = [xml](Get-Content (Join-Path $PSScriptRoot 'FifteenGame.Wpf\App.config') -Raw)
$serverUrl = [uri](($sourceConfig.configuration.appSettings.add | Where-Object key -EQ 'ServerConnection').value)
$usersUrl = [uri]::new($serverUrl, 'api/users/get-all')
$iis = Join-Path $env:ProgramFiles 'IIS Express\iisexpress.exe'
$webPath = Join-Path $PSScriptRoot 'FifteenGame.WebApi'
$clientPath = Join-Path $PSScriptRoot 'FifteenGame.Wpf\bin\Debug\FifteenGame.Wpf.exe'
$legacySolution = Join-Path $PSScriptRoot '..\..\9. Game DB\EF\FifteenGame\FifteenGame.sln'
$composePath = Join-Path $PSScriptRoot '..\..\compose.yaml'

& $msbuild $legacySolution /t:Restore /p:RestorePackagesConfig=true /nologo /v:minimal
if ($LASTEXITCODE -ne 0) { throw 'Could not restore NuGet packages for project 9 (EF).' }

foreach ($solution in @('FifteenGame.Server.sln', 'FifteenGame.Client.sln')) {
    & $msbuild (Join-Path $PSScriptRoot $solution) /restore /p:RestorePackagesConfig=true /p:Configuration=Debug /nologo /v:minimal
    if ($LASTEXITCODE -ne 0) { throw "Build failed for $solution." }
}

if (!(Test-LocalPort 55432)) {
    & docker compose -f $composePath up -d --wait
    if ($LASTEXITCODE -ne 0) { throw 'PostgreSQL could not start. Check that Docker Desktop is running.' }
}

$serverProcess = $null
try {
    if (!(Test-LocalPort $serverUrl.Port)) {
        $serverProcess = Start-Process -FilePath $iis -ArgumentList @(
            "/path:`"$webPath`"", "/port:$($serverUrl.Port)", '/systray:false'
        ) -WindowStyle Hidden -PassThru
    }

    $deadline = [DateTime]::UtcNow.AddSeconds(45)
    while ($true) {
        try {
            $reply = Invoke-RestMethod -Uri $usersUrl -Headers @{ Accept = 'application/json' } -UseBasicParsing -TimeoutSec 5
            if ($null -eq $reply -or $null -eq $reply.PSObject.Properties['Users']) {
                throw 'The response did not contain the expected list of users.'
            }
            break
        } catch {
            if (($serverProcess -and $serverProcess.HasExited) -or [DateTime]::UtcNow -ge $deadline) {
                throw "The Web API at $usersUrl could not query PostgreSQL. $($_.Exception.Message)"
            }
            Start-Sleep -Milliseconds 500
        }
    }

    Write-Host "Web API and PostgreSQL are ready at $serverUrl"
    $client = Start-Process -FilePath $clientPath -WorkingDirectory (Split-Path $clientPath) -PassThru
    $client.WaitForExit()
    if ($client.ExitCode -ne 0) { throw "The WPF client exited with code $($client.ExitCode)." }
} finally {
    if ($serverProcess -and !$serverProcess.HasExited) { Stop-Process -Id $serverProcess.Id }
}
