-- Índices das rotas de consulta. Idempotente: pode ser executado mais de uma vez.

-- Listagem de reuniões (filtros de planta e nível, ordenada por id) e seus totais
CREATE INDEX IF NOT EXISTS ix_reuniao_planta_nivel ON reuniao (planta_id, nivel, id);
CREATE INDEX IF NOT EXISTS ix_reuniao_nivel ON reuniao (nivel, id);
CREATE INDEX IF NOT EXISTS ix_piap_reuniao ON piap (reuniao_id, id);
CREATE INDEX IF NOT EXISTS ix_plano_acao_reuniao ON plano_acao (reuniao_id);

-- Dashboard: últimos snapshots da planta, medição e meta mais recentes por período e indicador
CREATE INDEX IF NOT EXISTS ix_snapshot_planta_periodo ON dashboard_snapshot (planta_id, periodo DESC, id DESC);
CREATE INDEX IF NOT EXISTS ix_indicador_valor_planta_periodo ON indicador_valor (planta_id, periodo, indicador_id, id DESC);
CREATE INDEX IF NOT EXISTS ix_meta_planta_indicador_periodo ON meta_indicador (planta_id, indicador_id, periodo, id DESC);

-- PIAPS: filtros, cadeia de escalonamento e comentários mais recentes
CREATE INDEX IF NOT EXISTS ix_piap_status ON piap (upper(status), id);
CREATE INDEX IF NOT EXISTS ix_piap_top3 ON piap (top3, id);
CREATE INDEX IF NOT EXISTS ix_escalonamento_piap ON escalonamento (piap_id, id);
CREATE INDEX IF NOT EXISTS ix_comentario_entidade ON comentario (entidade_tipo, entidade_id, criado_em DESC, id DESC);

-- Trilha de escalonamentos: filtros por nível
CREATE INDEX IF NOT EXISTS ix_escalonamento_origem ON escalonamento (nivel_origem, id);
CREATE INDEX IF NOT EXISTS ix_escalonamento_destino ON escalonamento (nivel_destino, id);

-- Resumo da reunião (piap já coberto por ix_piap_reuniao)
CREATE INDEX IF NOT EXISTS ix_indicador_valor_reuniao ON indicador_valor (reuniao_id, id);
