-- Índices das rotas de consulta. Idempotente: pode ser executado mais de uma vez.

-- Listagem de reuniões (filtros de planta e nível, ordenada por id) e seus totais
CREATE INDEX IF NOT EXISTS ix_reuniao_planta_nivel ON reuniao (planta_id, nivel, id);
CREATE INDEX IF NOT EXISTS ix_reuniao_nivel ON reuniao (nivel, id);
CREATE INDEX IF NOT EXISTS ix_piap_reuniao ON piap (reuniao_id, id);
CREATE INDEX IF NOT EXISTS ix_plano_acao_reuniao ON plano_acao (reuniao_id);
