using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class DashboardRepositorio(ExecutorSql executor) : IDashboardRepositorio
{
    private const string Periodos = """
        SELECT periodo FROM dashboard_snapshot WHERE planta_id = @PlantaId
        ORDER BY periodo DESC, id DESC LIMIT @Quantidade
        """;

    private static readonly string Consulta = $"""
        SELECT id, nome, codigo, coalesce(ativa, false) AS ativa FROM planta WHERE id = @PlantaId;

        SELECT s.id, s.planta_id, {Sql.Data("s.periodo")} AS periodo,
               coalesce(s.delay, 0) AS delay, coalesce(s.speed_loss, 0) AS speed_loss,
               coalesce(s.waste, 0) AS waste, coalesce(s.oee, 0) AS oee,
               s.kpi_json::text AS kpi_json, coalesce(s.recalculado, false) AS recalculado
        FROM dashboard_snapshot s WHERE s.planta_id = @PlantaId
        ORDER BY s.periodo DESC, s.id DESC LIMIT @Quantidade;

        SELECT id, nome, coalesce(unidade, '%') AS unidade, coalesce(meta, 0) AS meta,
               coalesce(limite_verde, 0) AS limite_verde, coalesce(limite_amarelo, 0) AS limite_amarelo
        FROM indicador;

        SELECT DISTINCT ON (v.periodo, v.indicador_id)
               v.id AS medicao_id, v.indicador_id, {Sql.Data("v.periodo")} AS periodo,
               coalesce(v.real, 0) AS real, coalesce(v.acumulado, 0) AS acumulado,
               v.override_valor, coalesce(v.origem, 'SISTEMA') AS origem,
               count(*) OVER (PARTITION BY v.periodo)::int AS total_no_periodo
        FROM indicador_valor v
        WHERE v.planta_id = @PlantaId AND v.periodo IN ({Periodos})
        ORDER BY v.periodo, v.indicador_id, v.id DESC;

        SELECT DISTINCT ON (m.periodo, m.indicador_id)
               m.indicador_id, {Sql.Data("m.periodo")} AS periodo, m.valor, m.tipo_periodo
        FROM meta_indicador m
        WHERE m.planta_id = @PlantaId AND m.periodo IN ({Periodos})
        ORDER BY m.periodo, m.indicador_id, m.id DESC;
        """;

    public Task<DashboardDados?> ObterAsync(int plantaId, int quantidadeSnapshots, CancellationToken ct) =>
        executor.ExecutarAsync<DashboardDados?>(Consulta, new { PlantaId = plantaId, Quantidade = quantidadeSnapshots },
            async r =>
            {
                var planta = await r.ReadSingleOrDefaultAsync<Planta>();
                if (planta is null) return null;

                return new DashboardDados(planta,
                    (await r.ReadAsync<SnapshotLinha>()).AsList(),
                    (await r.ReadAsync<IndicadorLinha>()).AsList(),
                    (await r.ReadAsync<MedicaoPeriodoLinha>()).AsList(),
                    (await r.ReadAsync<MetaLinha>()).AsList());
            }, ct);
}
