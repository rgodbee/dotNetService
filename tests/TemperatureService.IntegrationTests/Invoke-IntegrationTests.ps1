<#
.SYNOPSIS
    Publishes and starts TemperatureService as a console process, then exercises
    POST /api/temperature/convert over HTTP to verify end-to-end behavior.
#>
[CmdletBinding()]
param(
    [string]$ProjectPath = (Join-Path $PSScriptRoot "..\..\src\TemperatureService\TemperatureService.csproj"),
    [string]$BaseUrl = "http://localhost:5266",
    [int]$StartupTimeoutSeconds = 30
)

$ErrorActionPreference = "Stop"
$script:failures = @()
$process = $null
$publishDir = Join-Path ([System.IO.Path]::GetTempPath()) "TemperatureService-IntegrationTests-$([guid]::NewGuid())"

function Assert-Equal {
    param($Actual, $Expected, [string]$Description)
    if ($Actual -ne $Expected) {
        $message = "FAIL: $Description - expected '$Expected' but got '$Actual'"
        $script:failures += $message
        Write-Host $message -ForegroundColor Red
    } else {
        Write-Host "PASS: $Description" -ForegroundColor Green
    }
}

try {
    Write-Host "Publishing service to $publishDir..."
    dotnet publish $ProjectPath -c Release -o $publishDir | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }

    $dllPath = Join-Path $publishDir "TemperatureService.dll"

    Write-Host "Starting service at $BaseUrl..."
    $env:ASPNETCORE_URLS = $BaseUrl
    $process = Start-Process -FilePath "dotnet" -ArgumentList $dllPath -PassThru -WindowStyle Hidden

    $ready = $false
    $deadline = (Get-Date).AddSeconds($StartupTimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        try {
            Invoke-RestMethod -Uri "$BaseUrl/swagger/v1/swagger.json" -Method Get -TimeoutSec 2 | Out-Null
            $ready = $true
            break
        } catch {
            Start-Sleep -Seconds 1
        }
    }
    if (-not $ready) { throw "Service did not become ready within $StartupTimeoutSeconds seconds" }

    Write-Host "Service is ready. Running integration tests..."

    $result = Invoke-RestMethod -Uri "$BaseUrl/api/temperature/convert" -Method Post -ContentType "application/json" -Body '{"value":212,"fromUnit":"Fahrenheit","toUnit":"Celsius"}'
    Assert-Equal -Actual $result.convertedValue -Expected 100 -Description "212F converts to 100C"

    $result = Invoke-RestMethod -Uri "$BaseUrl/api/temperature/convert" -Method Post -ContentType "application/json" -Body '{"value":100,"fromUnit":"Celsius","toUnit":"Fahrenheit"}'
    Assert-Equal -Actual $result.convertedValue -Expected 212 -Description "100C converts to 212F"

    $result = Invoke-RestMethod -Uri "$BaseUrl/api/temperature/convert" -Method Post -ContentType "application/json" -Body '{"value":50,"fromUnit":"Celsius","toUnit":"Celsius"}'
    Assert-Equal -Actual $result.convertedValue -Expected 50 -Description "Same-unit passthrough returns original value"

    try {
        Invoke-RestMethod -Uri "$BaseUrl/api/temperature/convert" -Method Post -ContentType "application/json" -Body '{"value":100,"fromUnit":"Kelvin","toUnit":"Celsius"}' -ErrorAction Stop | Out-Null
        Assert-Equal -Actual "200" -Expected "400" -Description "Invalid unit returns 400"
    } catch {
        $statusCode = [int]$_.Exception.Response.StatusCode
        Assert-Equal -Actual $statusCode -Expected 400 -Description "Invalid unit returns 400"
    }
}
finally {
    if ($process -and -not $process.HasExited) {
        Write-Host "Stopping service (PID $($process.Id))..."
        Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
    }
    if (Test-Path $publishDir) {
        Remove-Item -Path $publishDir -Recurse -Force -ErrorAction SilentlyContinue
    }
}

if ($failures.Count -gt 0) {
    Write-Host ""
    Write-Host "$($failures.Count) assertion(s) failed:" -ForegroundColor Red
    $failures | ForEach-Object { Write-Host "  $_" -ForegroundColor Red }
    exit 1
}

Write-Host ""
Write-Host "All integration tests passed." -ForegroundColor Green
exit 0
