# Decisões técnicas

O desenho completo está em [docs/design.md](docs/design.md). Aqui ficam as decisões, o que foi medido e o que ficou de fora.

## Abordagem

| Decisão | Motivo | Custo |
|---|---|---|
| Minimal API em .NET 10 | Seis rotas de leitura não pedem mais estrutura que isso | Validação de parâmetros escrita à mão |
| Dapper com SQL explícito | As consultas usam `DISTINCT ON`, `LATERAL`, CTE recursiva e vários resultados por comando; o SQL fica visível e fácil de analisar | Colunas e tipos são conferidos só em execução, por isso cada rota tem teste de integração com PostgreSQL real |
| Regras de negócio em um projeto sem dependência de banco ou web | Semáforo, metas, tendência, prioridade e saúde operacional são testáveis isoladamente | Um passo de montagem entre as linhas do banco e o contrato JSON |
| Uma ida ao banco por requisição | Elimina as consultas dentro de laço do legado | O comando do resumo devolve nove conjuntos de resultados e precisa ser lido na ordem |
| Fonte de dados única com pool | O legado abre uma conexão nova por consulta (pool desligado) | Nenhum relevante |
| Sem cache | Com as consultas corrigidas, o p95 medido ficou muito abaixo do alvo | Toda requisição vai ao banco |
| Paginação por `limit`/`offset` | Compatível com o contrato e suficiente para o volume fornecido | Páginas muito distantes ficam mais caras |

## Comandos por requisição

Valor de `consultas_sql` informado por cada sistema na mesma carga:

| Rota | Legado | Nova API |
|---|---:|---:|
| `/api/reunioes` | 61 | 1 |
| `/api/dashboard/1` | 96 | 1 |
| `/api/piaps` | 45 | 1 |
| `/api/escalonamentos` | 20 | 1 |
| `/api/reunioes/1/resumo` | 28 | 1 |

## Desempenho

Medido com `node scripts/comparar.mjs`: 30 chamadas em sequência por rota, depois de 3 de aquecimento, com a carga fornecida. Máquina local (Intel i7-12700H, 24 GB, Windows 11), PostgreSQL 16.16 em Docker, APIs em Release. Tempos em milissegundos.

| Rota | Legado, esquema original (p50 / p95) | Nova API, sem índices novos (p50 / p95) | Nova API, com índices (p50 / p95) | Legado, com índices (p50 / p95) |
|---|---:|---:|---:|---:|
| `/health` | 9,4 / 11,7 | 1,2 / 1,9 | 1,3 / 1,9 | 9,9 / 11,7 |
| `/api/reunioes` | 582,0 / 629,9 | 20,2 / 26,5 | 2,5 / 3,5 | 564,4 / 613,0 |
| `/api/dashboard/1` | 938,5 / 1009,5 | 10,7 / 13,9 | 4,1 / 6,2 | 908,6 / 982,9 |
| `/api/piaps` | 458,7 / 523,8 | 20,6 / 26,4 | 2,9 / 3,7 | 454,7 / 484,4 |
| `/api/escalonamentos` | 195,5 / 215,9 | 2,2 / 3,3 | 2,8 / 4,1 | 194,0 / 234,6 |
| `/api/reunioes/1/resumo` | 251,8 / 296,1 | 12,0 / 14,5 | 4,1 / 4,9 | 262,9 / 304,0 |

Leitura dos números:

- A meta era p95 abaixo de 100 ms em todas as rotas. O maior p95 da nova API foi de 6,2 ms com índices e 26,5 ms sem eles.
- Os índices sozinhos quase não mudam o legado: o tempo dele está no número de consultas e na abertura de conexões, não só no plano de cada consulta.
- `/api/escalonamentos` já era rápida sem índices novos; a diferença entre as duas colunas nessa rota está dentro da variação entre execuções.

## Índices

Cada índice foi comparado com `EXPLAIN (ANALYZE, BUFFERS)` na consulta que ele atende, com o índice presente e removido dentro de uma transação desfeita em seguida. Mediana de cinco execuções depois de uma de aquecimento.

| Índice | Sem o índice | Com o índice | Mudança no plano |
|---|---|---|---|
| `ix_comentario_entidade` | 16,93 ms, 7081 blocos | 0,16 ms, 37 blocos | Varredura sequencial de `comentario` → busca por entidade |
| `ix_plano_acao_reuniao` | 13,23 ms, 5373 blocos | 0,32 ms, 107 blocos | Varredura sequencial de `plano_acao` → busca por reunião |
| `ix_indicador_valor_planta_periodo` | 4,52 ms, 1460 blocos | 0,77 ms, 82 blocos | Varredura sequencial → *bitmap* por planta e período |
| `ix_piap_reuniao` | 4,16 ms, 3655 blocos | 0,28 ms, 107 blocos | Varredura sequencial de `piap` → somente índice |
| `ix_indicador_valor_reuniao` | 3,51 ms, 1451 blocos | 0,21 ms, 13 blocos | Varredura sequencial → *bitmap* por reunião |
| `ix_meta_planta_indicador_periodo` | 2,68 ms, 487 blocos | 1,80 ms, 515 blocos | Varredura sequencial → *bitmap*; ganho menor, confirmado em 15 execuções (2,65–2,77 ms contra 1,78–1,80 ms) |
| `ix_escalonamento_piap` | 1,57 ms, 253 blocos | 0,14 ms, 45 blocos | Varredura sequencial → busca por PIAP |
| `ix_snapshot_planta_periodo` | 0,94 ms, 315 blocos | 0,10 ms, 12 blocos | Varredura sequencial e ordenação → leitura já ordenada |
| `ix_reuniao_planta_nivel` | 0,29 ms, 82 blocos | 0,08 ms, 14 blocos | Chave primária com filtro → busca por planta e nível |

Cinco índices foram escritos, medidos e **retirados** por não mudarem o plano: `reuniao (nivel, id)`, `piap (upper(status), id)`, `piap (top3, id)`, `escalonamento (nivel_origem, id)` e `escalonamento (nivel_destino, id)`. Com os valores frequentes desta carga, percorrer a chave primária na ordem pedida e parar no limite é mais barato. Se algum desses filtros passar a ser muito seletivo, vale medir de novo.

## Compatibilidade com o legado

`scripts/comparar.mjs` chama os dois sistemas em 31 combinações de rota e filtro, inclusive entradas inválidas, ignora os campos acrescentados e falha em qualquer divergência fora da lista abaixo. Resultado com a carga completa: nenhuma divergência não explicada.

| # | Legado | Nova API | Motivo |
|---|---|---|---|
| 1 | No resumo, OEE entre 75 e 85 sai verde | Amarelo, como no painel | Correção |
| 2 | O painel traz 8 medições quaisquer por período (`LIMIT 8` sem ordem); 2.982 de 3.752 pares planta/dia têm mais que isso | Uma medição por indicador (a de maior `id`) e `total_medicoes` no snapshot | Garante os quatro indicadores e um resultado estável |
| 3 | Escolhe sem ordem entre linhas repetidas de meta. Os 10.568 grupos de planta, indicador e período têm repetição; o valor é igual, mas em 9.100 o `tipo_periodo` varia | A linha de maior `id` | Resultado estável. No legado, o escolhido chegou a mudar depois da criação dos índices |
| 4 | Ordem de várias listas internas indefinida | Ordem definida | Resultado estável |
| 5 | Erro 500 devolve a mensagem da exceção | Só `erro`; o detalhe vai para o log | Segurança |
| 6 | Falhas secundárias são engolidas | A falha vira erro | Não apresentar dado incompleto como completo |
| 7 | `/health` com banco fora responde 500 e inclui contadores globais | 503, com `status`, `servico` e `banco` | Convenção de sondas |
| 8 | `override_valor` com vírgula (`4,49`) é lido como 449 | Lido como 4,49 | Correção |

As diferenças 5, 6 e 8 e o estado de banco indisponível da 7 não aparecem na comparação com a carga normal. Os testes cobrem o corpo do erro 500 (5), a leitura de `4,49` (8) e o 503 do `/health` (7). A diferença 6 não tem teste próprio: ela decorre de não haver captura de erro nas consultas.

## Campos vazios no banco

A carga fornecida não tem PIAP sem autor, reunião sem status nem escalonamento sem nível. Se esses casos aparecerem, as respostas diferem do legado, e a comparação automática não os cobre:

| Caso | Legado | Nova API |
|---|---|---|
| PIAP sem autor, campo `criado_por_id` | `0` | `null` |
| Reunião sem status, no resumo | `""` | `"ABERTA"`, como na lista de reuniões |
| Escalonamento sem nível, dentro de um PIAP | `"N1"` e `"N2"` | `""` |
| Escalonamento sem nível, em `escalonamento_anterior` | `null` | `""` |

## Mapa das unidades

O mapa pede `/api/dashboard/{id}?dias=1` para cada planta (12 requisições em paralelo, cada uma com uma ida ao banco), sem rota nova. Cada bloco aparece quando a sua resposta chega, e a falha de uma não afeta as outras. Se o número de plantas crescer, vale criar uma rota que devolva a situação de todas numa só consulta.

A situação do mapa usa só o **último dia**. A saúde do bloco "Precisa de atenção" usa a média dos últimos 30 snapshots, como o painel já fazia, e por isso as duas podem diferir para a mesma planta. Na carga fornecida, a janela de 30 snapshots classifica as 12 unidades como críticas; o último dia distingue entre elas. Cada tela diz qual recorte está mostrando.

## Limites conhecidos

- **Leituras durante escritas.** Cada requisição envia um comando com várias consultas, no nível de isolamento padrão. Se houver escrita simultânea, as listas de uma mesma resposta podem refletir momentos diferentes. Hoje o sistema só lê; com escrita, uma transação `REPEATABLE READ` resolveria.

## O que ficou de fora

- **Autenticação e autorização.** As rotas continuam abertas, como no legado. Seria o primeiro item antes de qualquer exposição fora da máquina local.
- **Escrita.** O escopo é de consulta.
- **Cache.** Os tempos medidos não justificam a complexidade de invalidação.
- **Paginação por cursor.** Entraria se o volume crescesse a ponto de o `offset` pesar.
- **Alterações no esquema.** Só índices. Restrições como unicidade de meta por planta, indicador e período resolveriam a diferença 3 na origem, mas exigiriam tratar os dados existentes.
- **Teste de carga concorrente.** As medições são sequenciais; não dizem como o sistema se comporta com muitos usuários ao mesmo tempo.
