#!/usr/bin/env bash
set -euo pipefail

if [ $# -lt 1 ]; then
  echo "Uso: $0 <nombre-migracion>"
  exit 1
fi

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

dotnet tool restore
dotnet ef migrations add "$1" \
  --project Eventos.Infrastructure \
  --startup-project Eventos.Api \
  --output-dir Persistence/Migrations
