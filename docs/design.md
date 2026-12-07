# CR Digital — Design da nova solução

Data: 2026-12-04 · Status: aprovado

## 1. Intenção

Reconstruir o backend do CR Digital (`legado/`) em .NET 10 LTS e entregar uma interface web que consuma as rotas. É um desafio técnico avaliado como **fullstack**. O que se quer demonstrar: consultas eficientes, regras de negócio testadas e decisões documentadas.

Referências: `README.md`, `docs/use-cases.md`, `sql/schema.sql`, `legado/`.

## 2. Objetivos, não objetivos, anti-objetivos

**Objetivos**

- As seis rotas `GET` do legado, com o mesmo contrato, salvo as diferenças da seção 6.
- Número fixo de comandos SQL por requisição, independente do volume retornado.
- Testes unitários das regras de negócio e do tratamento de erros; testes de integração com PostgreSQL real.
- Interface web para as consultas.
- `DECISOES.md` com escolhas, otimizações, trade-offs e medições antes e depois.
- Instruções reproduzíveis para compilar, executar e testar, com foco em Windows PowerShell e equivalente para Linux/macOS.

**Não objetivos (primeira entrega)**

- Ações de escrita (abrir reunião, presença, cronômetro, registrar PIAPS, escalonar, planos de ação, override).
- Reprocessamento histórico e cascateamento N1→N5.
- Autenticação, autorização, deploy em nuvem.

**Anti-objetivos** (fariam o projeto falhar mesmo funcionando)

- Ficar mais rápido mudando o contrato sem avisar.
- Esconder consulta ruim atrás de cache.
- Camadas e padrões sem uso real (mediadores, CQRS formal, microsserviços).

## 3. Restrições

- .NET 10 LTS; PostgreSQL 16 do `docker-compose.yml`; Node.js 22.12+ (exigido pelas ferramentas da interface).
- `sql/schema.sql`, `sql/dados/`, `scripts/` existentes e `legado/` não são alterados.
- Variáveis de ambiente iguais às do legado: `PORT` (padrão 3300), `PGR_DB_HOST`, `PGR_DB_PORT`, `PGR_DB_NAME`, `PGR_DB_USER`, `PGR_DB_PASSWORD`, com os mesmos padrões.
- Dados são fictícios.

## 4. Abordagens consideradas

| Abordagem | Ponto forte | Custo |
|---|---|---|
| **A. Minimal API + Dapper + React** | Controle total do SQL; cada otimização é explicável | SQL e mapeamento manuais |
| B. Minimal API + EF Core + React | Menos código de consulta, modelo tipado | SQL gerado precisa ser vigiado |
| C. Minimal API + Dapper + Blazor | Uma linguagem só | Demonstra menos o ecossistema web esperado de fullstack |

**Escolhida: A**, porque o desafio é principalmente sobre consultas lentas.

## 5. Arquitetura

```
backend/
  CrDigital.sln
  src/CrDigital.Core/            regras puras e modelos de resposta; sem dependência de banco ou HTTP
  src/CrDigital.Infrastructure/  Npgsql + Dapper; um repositório de leitura por área
  src/CrDigital.Api/             Minimal API, validação de parâmetros, erros
  tests/CrDigital.UnitTests/         xUnit
  tests/CrDigital.IntegrationTests/  xUnit + PostgreSQL em container (Testcontainers)
frontend/                        React + TypeScript + Vite
sql/indices.sql                  índices novos, idempotentes
scripts/indices.ps1, indices.sh  aplica os índices depois da carga
scripts/comparar.mjs             compara respostas e latência com o legado
```

Áreas: reuniões, dashboard, PIAPS, escalonamentos. Fluxo: endpoint valida → repositório consulta → regras do Core classificam e montam a resposta. Os endpoints dependem de interfaces dos repositórios, para testar erros sem banco.

## 6. Contrato da API

Mesmas rotas, mesmos nomes de campos em `snake_case`, mesmos envelopes (`total`, `tempo_ms`, `consultas_sql`, `itens`), mesmos formatos de data (`yyyy-MM-dd`, `yyyy-MM-dd HH:mm:ss`). O código do legado é a referência de formato campo a campo.

| Rota | Filtros herdados do legado | Limite padrão |
|---|---|---|
| `GET /health` | — | — |
| `GET /api/reunioes` | `plantaId`, `nivel`, `turno` (A/MANHA, B/TARDE, C/NOITE; outro valor é ignorado) | 12 |
| `GET /api/dashboard/{plantaId}` | `dias` (1–30; fora disso é ignorado) = quantidade de snapshots | 10 |
| `GET /api/piaps` | `status`, `top3` | 12 |
| `GET /api/escalonamentos` | `nivelOrigem`, `nivelDestino` | 15 |
| `GET /api/reunioes/{id}/resumo` | — | — |

Ordenação das listas: `id` crescente, como no legado. Snapshots: `periodo` e `id` decrescentes.

### 6.1 Acréscimos (não quebram quem já consome)

- `limit` (1–100) e `offset` (≥0) nas três listagens; resposta ganha `limit`, `offset`, `tem_mais`. `total` continua sendo a quantidade de itens da página.
- `ordem=asc|desc` nas listagens (padrão `asc`), para a interface mostrar os mais recentes.
- `GET /api/plantas`, para o seletor de planta da interface.
- `prioridade` (P0–P3) em cada PIAP, `status_tempo` em cada reunião, `saude_operacional` no dashboard. São regras que o legado calcula e só guarda em memória.
- `cadeia_anterior` em cada escalonamento: todos os elos anteriores, do mais próximo ao mais antigo. `escalonamento_anterior` continua igual.
- `tipo_movimento` em cada escalonamento (direto, acelerado, emergencial, reabertura ou devolução).
- `criado_por` (id, nome e cargo) em cada PIAP do resumo, ao lado do `criado_por_id` herdado: o autor nem sempre está na lista de participantes.
- `meta` em cada indicador do resumo (pedido em `use-cases.md` §3.6 e ausente no legado).

### 6.2 Diferenças intencionais

| # | Legado | Novo | Motivo |
|---|---|---|---|
| 1 | No resumo, OEE entre 75 e 85 sai verde | Mesma regra do dashboard (amarelo) | Bug |
| 2 | Dashboard traz 8 medições quaisquer por período (`LIMIT 8` sem ordem); 2.982 de 3.752 pares planta/dia têm mais de 8 | `kpis` traz uma medição por indicador (a de maior `id`) e o snapshot ganha `total_medicoes` | Garante os 4 KPIs e resultado estável |
| 3 | Meta escolhida sem ordem entre várias linhas iguais de planta/indicador/período | A de maior `id` | Determinismo |
| 4 | Ordem de várias listas internas indefinida | Participantes por `pessoa_id`, pilares por `ordem`, demais por `id`; comentários de PIAP: 5 mais recentes | Determinismo |
| 5 | Erro 500 devolve a mensagem da exceção | Só `erro`; detalhe vai para o log | Segurança |
| 6 | Falhas secundárias são engolidas | Falha vira erro | Não devolver dado incompleto como completo |
| 7 | `/health` com banco fora: 500; inclui contadores globais; `servico: cr-digital-legado` | 503; `status`, `servico: cr-digital-api`, `banco` | Convenção de sondas |
| 8 | `override_valor` com vírgula (`4,49`) é lido como 449 | Lido como 4,49 | Bug |

Snapshots repetidos para a mesma planta e dia são mantidos na API, como no legado.

### 6.3 Erros

Corpo sempre com `erro` (mensagens do legado). 400: `plantaId`, `id`, `nivel`, `status`, `nivelOrigem`, `nivelDestino`, `limit`, `offset`, `ordem` inválidos, inclusive número fora do intervalo do tipo. 404: reunião ou planta inexistente, rota desconhecida. 405: método diferente de `GET`. 503: banco indisponível, ou consulta que excedeu o tempo limite (com mensagem própria). 500: inesperado.

## 7. Regras de negócio (no Core, com testes)

- **Valor efetivo:** `override_valor` quando for número (aceita vírgula ou ponto); senão `real`.
- **Semáforo:** OEE (maior é melhor): `>= limite_verde` verde; `>= limite_amarelo` amarelo; senão vermelho. Demais: `<= limite_verde` verde; `<= limite_amarelo` amarelo; senão vermelho.
- **Meta:** valor de `meta_indicador`; se ausente ou não numérico, `indicador.meta`. `tipo_periodo` padrão `DIA`.
- **Tendência:** de `kpi_json` (`tendencia` ou `trend`); se ausente, `ESTAVEL`; se o JSON for inválido, comparar OEE com o snapshot anterior da lista (margem 0,5), como no legado.
- **Plano em aberto:** `concluido = false` e status diferente de `CONCLUIDO` e `CANCELADO`.
- **Tempo da reunião, prioridade do PIAP, saúde da planta, classificação do salto de nível:** portados do legado com os mesmos limiares.

## 8. Desempenho

- Pool de conexões ligado, uma fonte de dados compartilhada.
- Meta de comandos por requisição: uma ida ao banco por rota (várias consultas no mesmo comando quando necessário). Nenhuma consulta dentro de laço. `consultas_sql` informa os comandos enviados.
- Agregações no PostgreSQL; a cadeia de escalonamento usa consulta recursiva.
- SQL sempre parametrizado.
- Índices em `sql/indices.sql` para as colunas de filtro, junção e ordenação das rotas; cada um justificado com `EXPLAIN ANALYZE` no `DECISOES.md`. Índice sem ganho medido não entra.
- Alvo: p95 abaixo de 100 ms por rota na máquina local, com a carga fornecida. Medido, não presumido.
- Sem cache na primeira entrega.

## 9. Interface

Em português, consumindo só a API. Em desenvolvimento, o Vite encaminha `/api` e `/health` ao backend.

### 9.1 Direção visual: painel modular claro

Pesquisa no Dribbble (buscas por painel industrial, manufatura e OEE). Três famílias aparecem:

| Família | Avaliação |
|---|---|
| Escura e cinematográfica, com foto da planta e tipografia gigante ([exemplo](https://dribbble.com/shots/27755812-Dashboard-Design-Industrial-Plant-Monitoring)) | Impacta, mas depende de imagens que não temos e compete com os dados |
| Modular clara, com cartões, abas e cor de destaque ([exemplo](https://dribbble.com/shots/27944977-Dashboard-for-Manufacturing-Polyq)) | Lê bem tabelas e textos longos, que são a maior parte do sistema |
| Tabelas e medidores de OEE ([busca](https://dribbble.com/search/oee-dashboard)) | Densa; medidores circulares ocupam espaço e dificultam comparar |

**Escolha:** modular clara, com modo escuro para uso em sala de controle. Os exemplos servem de referência de organização; nenhum layout, imagem ou marca é copiado.

- **Estrutura:** menu lateral estreito com ícone e texto; cabeçalho com título e seletor de planta; conteúdo em cartões.
- **Painel:** fileira dos 4 KPIs com número grande; abaixo, um gráfico pequeno por KPI (nunca dois eixos); bloco "Precisa de atenção" com os KPIs fora da meta e a saúde da planta.
- **Cores:** fundo `#f9f9f9`, cartão `#ffffff`, texto `#191919` e `#666666`, destaque e linhas de gráfico `#257de0`. Semáforo reservado a estado: `#0aac23`, `#fbb315`, `#dc3c3d`, sempre com ícone e texto. Escuro: fundo `#0b0b0b`, cartão `#191919`, texto `#efefef` e `#9c9c9c`, destaque `#338ced`.
- **Tipografia:** fonte de sistema; algarismos tabulares em tabelas.
- **Gráficos:** linhas de 2 px, grade discreta, dica ao passar o mouse e opção de ver em tabela.

### 9.2 Telas

| Tela | Conteúdo |
|---|---|
| Painel | 4 cartões de KPI com valor efetivo, meta, acumulado, semáforo e marca de override; saúde da planta; tendência dos snapshots (um ponto por dia, o de maior `id`) |
| Reuniões | Filtros de planta, nível e turno; tabela paginada, mais recentes primeiro |
| Resumo da reunião | Dados, presença, barras de tempo por pilar, indicadores, planos de ação, PIAPS, comentários |
| PIAPS | Filtros de status e Top 3; cartões com marcadores, prioridade, escalonamentos e comentários |
| Escalonamentos | Filtros de nível; linha do tempo N1→N5 |

Toda tela trata carregando, vazio e erro. Layout para desktop, utilizável em tablet.

## 10. Testes

- **Unitários (xUnit):** cada regra da seção 7, com os limites exatos; validação de parâmetros; mapeamento de erros 400/404/405/503/500 com repositórios falsos.
- **Integração:** schema e índices reais, dados pequenos e controlados; cada rota, filtros, paginação e as diferenças da seção 6.2. Exigem Docker.
- **Interface (Vitest + Testing Library):** semáforo, estados de erro e vazio, filtros.
- **Comparação:** `scripts/comparar.mjs` chama legado e novo, aponta diferenças fora das listadas em 6.2 e mede p50/p95.

## 11. Repositório e entrega

- GitHub `cr-digital-rotinas-industriais`, privado.
- Primeiro commit: o material recebido, sem alterações (incluindo os CSVs). Trabalho em branch, integrado por pull request.
- GitHub Actions: compilar e testar backend e interface.
- `README.md` original preservado; instruções da solução em `SOLUCAO.md`; decisões em `DECISOES.md`.

## 12. Ordem de construção

1. Repositório, banco carregado, legado rodando, respostas e tempos de referência.
2. Regras do Core com testes.
3. Rotas, uma por vez, com testes de integração e índices.
4. Comparação com o legado e medições.
5. Interface.
6. Documentação e CI.

## 13. A cargo de quem implementa

Versões estáveis atuais das bibliotecas, organização interna dos arquivos, biblioteca de gráfico e ícones, forma do container da API (opcional).
