#!/usr/bin/env pwsh
# Starts the built OrderFlow API, checks every starter endpoint over real HTTP, then stops the server.
# Run after building: pwsh -NoProfile -File ./scripts/smoke-test.ps1
# Uses port 5055 by default so it never talks to an API you started for the labs on port 5050.
[CmdletBinding()]
param(
    [int]$Port = 5055,
    [string]$Configuration = 'Debug',
    [int]$TimeoutSeconds = 30
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$dll = Join-Path $root "src/OrderFlow.Api/bin/$Configuration/net10.0/OrderFlow.Api.dll"
$baseUrl = "http://localhost:$Port"
$seedId = '10000000-0000-0000-0000-000000000003'
$logFile = Join-Path ([IO.Path]::GetTempPath()) "orderflow-smoke-$PID.out.log"
$errFile = Join-Path ([IO.Path]::GetTempPath()) "orderflow-smoke-$PID.err.log"

function Invoke-Api {
    param([string]$Method, [string]$Path, [string]$Body)

    $parameters = @{
        Method             = $Method
        Uri                = "$baseUrl$Path"
        SkipHttpErrorCheck = $true
        TimeoutSec         = 10
    }
    if ($Body) {
        $parameters.ContentType = 'application/json'
        $parameters.Body = $Body
    }

    $response = Invoke-WebRequest @parameters
    # problem+json responses arrive as bytes; decode every body the same way.
    $text = [Text.Encoding]::UTF8.GetString($response.RawContentStream.ToArray())
    [pscustomobject]@{
        Status   = [int]$response.StatusCode
        Location = [string]($response.Headers['Location'] | Select-Object -First 1)
        Json     = if ($text) { $text | ConvertFrom-Json } else { $null }
    }
}

function Assert-That {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw "Smoke check failed: $Message" }
    Write-Host "PASS $Message"
}

function Test-Listening {
    try {
        Invoke-WebRequest -Uri "$baseUrl/health" -TimeoutSec 2 | Out-Null
        return $true
    }
    catch {
        return $false
    }
}

if (-not (Test-Path $dll)) {
    throw "Build output not found at $dll. Run: dotnet build ./OrderFlow.sln"
}
if (Test-Listening) {
    throw "Something is already answering on $baseUrl. Stop it or pass -Port with a free port."
}

$server = Start-Process -FilePath 'dotnet' -ArgumentList @("`"$dll`"", '--urls', $baseUrl) `
    -WorkingDirectory (Split-Path -Parent $dll) -PassThru -NoNewWindow `
    -RedirectStandardOutput $logFile -RedirectStandardError $errFile

$succeeded = $false
try {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while (-not (Test-Listening)) {
        if ($server.HasExited) { throw "The API exited early with code $($server.ExitCode)." }
        if ((Get-Date) -gt $deadline) { throw "The API did not answer within $TimeoutSeconds seconds." }
        Start-Sleep -Milliseconds 250
    }

    $health = Invoke-Api GET '/health'
    Assert-That ($health.Status -eq 200 -and $health.Json.status -eq 'ok') 'GET /health returns 200 and status ok'

    $list = Invoke-Api GET '/orders'
    $orders = @($list.Json)
    Assert-That ($list.Status -eq 200 -and $orders.Count -eq 6) 'GET /orders returns the six seed orders'
    Assert-That ($orders[0].customerTier -eq 'Standard' -and $orders[0].status -eq 'Pending') 'enums are JSON strings'

    $seed = Invoke-Api GET "/orders/$seedId"
    Assert-That ($seed.Status -eq 200 -and $seed.Json.id -eq $seedId -and $seed.Json.customerTier -eq 'Gold') 'GET /orders/{seedId} returns the seed order'

    $orderJson = '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":2,"unitPrice":12.50}]}'
    $created = Invoke-Api POST '/orders' $orderJson
    Assert-That ($created.Status -eq 201) 'POST /orders returns 201'
    Assert-That ($created.Location -eq "/orders/$($created.Json.id)") 'POST /orders returns a Location header for the new order'
    Assert-That ($created.Json.status -eq 'Pending' -and [decimal]$created.Json.total -eq 23.75) 'created order is Pending with total 23.75'

    $fetched = Invoke-Api GET $created.Location
    Assert-That ($fetched.Status -eq 200 -and $fetched.Json.id -eq $created.Json.id) 'GET Location returns the created order'

    $missing = Invoke-Api GET '/orders/00000000-0000-0000-0000-000000000000'
    Assert-That ($missing.Status -eq 404) 'GET /orders/{unknownId} returns 404'

    $invalid = Invoke-Api POST '/orders' '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[]}'
    Assert-That ($invalid.Status -eq 400 -and $null -ne $invalid.Json.errors.lines) 'POST /orders with no lines returns a 400 validation problem'

    $unknownTier = Invoke-Api POST '/orders' '{"customerEmail":"learner@example.test","customerTier":"Platinum","lines":[]}'
    Assert-That ($unknownTier.Status -eq 400) 'POST /orders with an unknown tier returns 400'

    $succeeded = $true
    Write-Host "Smoke test passed against $baseUrl"
}
finally {
    if (-not $server.HasExited) {
        Stop-Process -Id $server.Id
        $server.WaitForExit(10000) | Out-Null
    }
    if (-not $succeeded) {
        Write-Host '--- API output ---'
        Get-Content $logFile, $errFile -ErrorAction SilentlyContinue | Write-Host
    }
    Remove-Item $logFile, $errFile -ErrorAction SilentlyContinue
}
