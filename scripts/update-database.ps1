$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot

Push-Location $Root
try {
    dotnet tool restore
    dotnet ef database update `
        --project Eventos.Infrastructure `
        --startup-project Eventos.Api
}
finally {
    Pop-Location
}
