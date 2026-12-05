INSERT INTO planta (id, nome, codigo, ativa) VALUES (1, 'Alfa', 'PL-01', true), (2, 'Beta', 'PL-02', true);
INSERT INTO pessoa (id, nome, email, cargo, planta_id) VALUES
 (1, 'Pessoa Um', 'um@simulado.local', 'Operador de Linha', 1),
 (2, 'Pessoa Dois', 'dois@simulado.local', 'Técnico de Processo', 1),
 (3, 'Pessoa Três', 'tres@simulado.local', 'Supervisor de Turno', 1),
 (4, 'Pessoa Quatro', 'quatro@simulado.local', 'Coordenador de Área', 2);
INSERT INTO pilar (id, descricao, ordem) VALUES (1, 'Segurança', 2), (2, 'Qualidade', 1);
INSERT INTO indicador (id, nome, unidade, meta, limite_verde, limite_amarelo) VALUES
 (1, 'Delay', '%', 8, 4, 8), (2, 'Speed Loss', '%', 10, 5, 10), (3, 'Waste', '%', 5, 2.5, 5), (4, 'OEE', '%', 85, 85, 75);

INSERT INTO reuniao (id, planta_id, nivel, data_reuniao, dia_semana, inicio, fim, status, campo_timer_segundos, resumo_texto) VALUES
 (1, 1, 'N1', '2026-03-10', 'terça-feira', '2026-03-10 07:00:00', '2026-03-10 07:45:00', 'CONCLUIDA', 601, 'Síntese 1'),
 (2, 1, 'N2', '2026-03-10', 'terça-feira', '2026-03-10 15:00:00', '2026-03-10 15:45:00', 'CONCLUIDA', 800, 'Síntese 2'),
 (3, 2, 'N1', '2026-03-11', 'quarta-feira', '2026-03-11 23:00:00', '2026-03-11 23:40:00', 'AGENDADA', 0, NULL);
INSERT INTO reuniao_usuario (reuniao_id, pessoa_id, presente, papel) VALUES
 (1, 3, false, NULL), (1, 1, true, 'Facilitador'), (1, 2, true, 'Secretário');
INSERT INTO reuniao_pilar (reuniao_id, pilar_id, timer_segundos, observacao) VALUES (1, 1, 100, 'Obs segurança'), (1, 2, 150, 'Obs qualidade');
INSERT INTO plano_acao (id, reuniao_id, planta_id, dono_id, descricao, prazo, status, semaforo, concluido) VALUES
 (1, 1, 1, 2, 'Plano aberto', '2026-04-01', 'EM_ANDAMENTO', 'VERMELHO', false),
 (2, 1, 1, NULL, 'Plano concluído', '2026-03-20', 'CONCLUIDO', 'VERDE', true),
 (3, 1, 1, 1, 'Plano cancelado', NULL, 'CANCELADO', 'AMARELO', false);
INSERT INTO piap (id, planta_id, reuniao_id, criado_por, problema, impacto, acao_imediata, top3, go_and_see, suporte_solicitado, status, criado_em) VALUES
 (1, 1, 1, 1, 'Problema 1', 'Parada de linha', 'Contenção 1', true, true, true, 'ABERTO', '2026-03-10 08:15:00'),
 (2, 1, 1, NULL, 'Problema 2', 'Sem efeito', 'Contenção 2', false, false, false, 'CONCLUIDO', '2026-03-10 08:20:00');

-- Dashboard: planta 1, dois snapshots no mesmo dia e um dia sem medições
INSERT INTO dashboard_snapshot (id, planta_id, periodo, delay, speed_loss, waste, oee, kpi_json, recalculado) VALUES
 (1, 1, '2026-03-09', 3, 3, 1, 90, NULL, false),
 (2, 1, '2026-03-10', 4, 4, 2, 80, '{"tendencia":"QUEDA"}', true),
 (3, 1, '2026-03-10', 6, 4, 2, 82, '{}', false);
INSERT INTO indicador_valor (id, planta_id, reuniao_id, indicador_id, periodo, real, acumulado, override_valor, origem, payload) VALUES
 (1, 1, 1, 4, '2026-03-10', 70, 71, NULL, 'SISTEMA', NULL),
 (2, 1, 1, 4, '2026-03-10', 90, 89, '80', 'OVERRIDE_MANUAL', NULL),
 (3, 1, 1, 1, '2026-03-10', 3, 3.1, NULL, 'TELEMETRIA', NULL),
 (4, 1, 1, 2, '2026-03-10', 12, 11, 'abc', 'TELEMETRIA', NULL),
 (5, 1, 2, 3, '2026-03-10', 2, 2.2, NULL, 'TELEMETRIA', NULL);
INSERT INTO meta_indicador (id, planta_id, indicador_id, periodo, valor, tipo_periodo) VALUES
 (1, 1, 4, '2026-03-10', '85', 'DIA'),
 (2, 1, 4, '2026-03-10', '88', 'MES'),
 (3, 1, 1, '2026-03-10', 'sem meta', NULL);

-- PIAPS 3 a 5: sem filhos e cadeia de escalonamento
INSERT INTO piap (id, planta_id, reuniao_id, criado_por, problema, impacto, acao_imediata, top3, go_and_see, suporte_solicitado, status, criado_em) VALUES
 (3, 1, 2, 2, 'Problema 3', NULL, NULL, false, false, false, 'EM_ANALISE', '2026-03-10 08:25:00'),
 (4, 2, NULL, 4, 'Problema 4', 'Perda de velocidade', 'Contenção 4', false, false, true, 'ABERTO', '2026-03-11 08:15:00');
INSERT INTO escalonamento (id, piap_id, nivel_origem, nivel_destino, campo_escalonado_id, motivo, criado_em) VALUES
 (1, 1, 'N1', 'N2', NULL, 'Subida 1', '2026-03-10 09:00:00'),
 (2, 1, 'N2', 'N3', 1, 'Subida 2', '2026-03-10 11:00:00'),
 (3, 1, 'N3', 'N4', 2, 'Subida 3', '2026-03-10 13:00:00'),
 (4, 1, 'N4', 'N5', 3, 'Subida 4', '2026-03-10 15:00:00'),
 (10, 4, 'N1', 'N3', 11, 'Ciclo A', '2026-03-11 09:00:00'),
 (11, 4, 'N3', 'N1', 10, 'Ciclo B', '2026-03-11 10:00:00'),
 (12, 4, 'N2', 'N2', 999, 'Anterior inexistente', '2026-03-11 11:00:00');
INSERT INTO comentario (id, entidade_tipo, entidade_id, pessoa_id, texto, criado_em)
SELECT n, 'PIAP', 1, CASE WHEN n = 7 THEN NULL ELSE 2 END, 'Comentário PIAP ' || n, timestamp '2026-03-10 12:00:00' + n * interval '1 minute'
FROM generate_series(1, 7) AS n;

-- Resumo da reunião 1: indicadores já inseridos (ids 1 a 4); comentários de plano e de reunião
INSERT INTO comentario (id, entidade_tipo, entidade_id, pessoa_id, texto, criado_em) VALUES
 (20, 'PLANO', 1, 1, 'Comentário do plano', '2026-03-10 13:00:00'),
 (21, 'REUNIAO', 1, 2, 'Comentário da reunião', '2026-03-10 13:10:00'),
 (22, 'REUNIAO', 1, NULL, 'Comentário sem autor', '2026-03-10 13:20:00');
