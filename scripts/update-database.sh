#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

dotnet tool restore
dotnet ef database update \
  --project Eventos.Infrastructure \
  --startup-project Eventos.Api
