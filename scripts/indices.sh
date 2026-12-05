#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
docker compose -f "$ROOT/docker-compose.yml" exec -T pgr-postgres \
  psql -v ON_ERROR_STOP=1 -U pgr_dev -d pgr_teste < "$ROOT/sql/indices.sql"
docker compose -f "$ROOT/docker-compose.yml" exec -T pgr-postgres \
  psql -U pgr_dev -d pgr_teste -c 'ANALYZE;'
echo "Índices aplicados"
