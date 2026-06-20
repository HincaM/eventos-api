param(
    [Parameter(Mandatory = $true, Position = 0)]
    [string]$Name
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot

Push-Location $Root
try {
    dotnet tool restore
    dotnet ef migrations add $Name `
        --project Eventos.Infrastructure `
        --startup-project Eventos.Api `
        --output-dir Persistence/Migrations
}
finally {
    Pop-Location
}
