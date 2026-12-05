$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $PSScriptRoot
$Compose = Join-Path $Root 'docker-compose.yml'

# O arquivo é copiado para o container para não depender da codificação do pipe do PowerShell.
docker compose -f $Compose cp (Join-Path $Root 'sql/indices.sql') pgr-postgres:/tmp/indices.sql
if ($LASTEXITCODE -ne 0) { throw 'Falha ao copiar sql/indices.sql' }
docker compose -f $Compose exec -T pgr-postgres psql -v ON_ERROR_STOP=1 -U pgr_dev -d pgr_teste -f /tmp/indices.sql -c 'ANALYZE;'
if ($LASTEXITCODE -ne 0) { throw 'Falha ao criar os índices' }
Write-Host 'Índices aplicados'
