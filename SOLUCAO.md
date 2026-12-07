# Como executar a solução

API em .NET 10 e interface em React sobre o PostgreSQL fornecido. O enunciado está no [README.md](README.md), o desenho em [docs/design.md](docs/design.md) e as decisões e medições em [DECISOES.md](DECISOES.md).

```
backend/    API (.NET 10): regras, acesso a dados, rotas e testes
frontend/   Interface (React + TypeScript + Vite)
sql/        Esquema e dados fornecidos; indices.sql acrescenta os índices
scripts/    Carga, índices e comparação com o legado
legado/     Sistema de referência, sem alterações
```

## Telas

### Computador

![Painel com indicadores, mapa das unidades e reuniões recentes](docs/imagens/painel.jpg)

| Fábrica viva | PIAPS |
|---|---|
| ![Mapa das unidades e detalhe da unidade escolhida](docs/imagens/fabrica.jpg) | ![Anomalias com prioridade, escalonamentos e comentários](docs/imagens/piaps.jpg) |

![Resumo de uma reunião: dados, presença e tempo por pilar](docs/imagens/reuniao.jpg)

### Celular

| Painel | Fábrica viva | Reuniões |
|---|---|---|
| <img src="docs/imagens/celular-painel.jpg" width="260" alt="Painel no celular"> | <img src="docs/imagens/celular-fabrica.jpg" width="260" alt="Mapa das unidades no celular"> | <img src="docs/imagens/celular-reunioes.jpg" width="260" alt="Reuniões em cartões no celular"> |

As imagens usam a carga de dados fictícios fornecida.

## Arquitetura

![Contêineres do sistema](docs/arquitetura/c4-2-conteineres.svg)

Os demais níveis do modelo C4 (contexto, componentes e fluxo de uma requisição), com observações, estão em [docs/arquitetura.md](docs/arquitetura.md).

## Pré-requisitos

- Docker com Compose, em execução
- SDK do .NET 10
- Node.js 22.12 ou superior
- Para a comparação com o legado: runtime do .NET 8

Todos os comandos partem da raiz do repositório.

## 1. Banco de dados

Windows PowerShell:

```powershell
.\scripts\carga.ps1
```

```powershell
.\scripts\indices.ps1
```

Linux, macOS ou WSL:

```bash
bash scripts/carga.sh
bash scripts/indices.sh
```

Na primeira execução, com o volume ainda vazio, a carga pode falhar na etapa do esquema: o PostgreSQL responde como pronto enquanto ainda está se inicializando. Execute a carga de novo.

A porta padrão é `55432`. Para outra, defina `PGR_DB_PORT` antes da carga e da API.

## 2. API

```bash
dotnet run --project backend/src/CrDigital.Api -c Release
```

Sobe em `http://localhost:3300`, a mesma porta do legado.

A documentação interativa fica em `http://localhost:3300/swagger`, e o documento OpenAPI em `/openapi/v1.json`. Os dois ficam ativos em qualquer ambiente porque a API só escuta em `localhost`; antes de expô-la na rede, restrinja o acesso.

| Variável | Padrão |
|---|---|
| `PORT` | `3300` |
| `PGR_DB_HOST` | `localhost` |
| `PGR_DB_PORT` | `55432` |
| `PGR_DB_NAME` | `pgr_teste` |
| `PGR_DB_USER` | `pgr_dev` |
| `PGR_DB_PASSWORD` | `pgr_dev_password` |

Os padrões são os do `docker-compose.yml` e servem só para o ambiente local.

| Rota | Parâmetros |
|---|---|
| `GET /health` | |
| `GET /api/plantas` | |
| `GET /api/reunioes` | `plantaId`, `nivel`, `turno`, `limit`, `offset`, `ordem` |
| `GET /api/reunioes/{id}/resumo` | |
| `GET /api/dashboard/{plantaId}` | `dias` (1 a 30) |
| `GET /api/piaps` | `status`, `top3`, `limit`, `offset`, `ordem` |
| `GET /api/escalonamentos` | `nivelOrigem`, `nivelDestino`, `limit`, `offset`, `ordem` |

## 3. Interface

Com a API em execução, em outro terminal:

```bash
npm ci --prefix frontend
npm run dev --prefix frontend
```

Abra `http://localhost:5173`. O servidor de desenvolvimento encaminha `/api` e `/health` para `http://localhost:3300`; para outro endereço, defina `API_URL`.

## 4. Testes

```bash
dotnet test backend/CrDigital.sln
```

Os testes de integração criam um PostgreSQL próprio em container, com o esquema e os índices reais; não usam o banco carregado.

```bash
npm test --prefix frontend
npm run build --prefix frontend
npm run lint --prefix frontend
```

## 5. Comparação com o legado

Precisa do banco carregado, do legado na porta 3300 e da nova API na 3310, cada um em um terminal.

Windows PowerShell:

```powershell
dotnet run --project .\legado -c Release
```

```powershell
$env:PORT = "3310"; dotnet run --project .\backend\src\CrDigital.Api -c Release
```

```powershell
node .\scripts\comparar.mjs
```

Linux, macOS ou WSL:

```bash
PORT=3300 dotnet run --project legado -c Release
PORT=3310 dotnet run --project backend/src/CrDigital.Api -c Release
node scripts/comparar.mjs
```

O script lista cada rota, marca as diferenças intencionais pelo número usado em `DECISOES.md`, mede a latência e termina com erro se houver divergência não explicada. `--sem-medir` pula a medição; `LEGADO` e `NOVO` mudam os endereços.
