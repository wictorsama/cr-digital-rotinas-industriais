using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class ReunioesRepositorio(ExecutorSql executor) : IReunioesRepositorio
{
    public Task<IReadOnlyList<ReuniaoLinha>> ListarAsync(FiltroReunioes filtro, Pagina pagina, CancellationToken ct)
    {
        var condicoes = new List<string>();
        if (filtro.PlantaId is not null) condicoes.Add("planta_id = @PlantaId");
        if (filtro.Nivel is not null) condicoes.Add("nivel = @Nivel");
        if (CondicaoDoTurno(filtro.Turno) is { } turno) condicoes.Add(turno);
        var direcao = Sql.Direcao(pagina.Descendente);

        // A página é recortada antes dos totais, que assim são calculados só para as linhas devolvidas.
        var sql = $"""
            WITH pagina AS (
                SELECT * FROM reuniao {Sql.Onde(condicoes)}
                ORDER BY id {direcao} LIMIT @Quantidade OFFSET @Offset
            )
            SELECT {Sql.ColunasReuniao("r")}, p.nome AS planta_nome, p.codigo AS planta_codigo,
                   u.total_participantes, u.total_presentes, pp.total_piaps, pl.total_planos_abertos
            FROM pagina r
            LEFT JOIN planta p ON p.id = r.planta_id
            CROSS JOIN LATERAL (
                SELECT count(*)::int AS total_participantes, count(*) FILTER (WHERE presente)::int AS total_presentes
                FROM reuniao_usuario WHERE reuniao_id = r.id) u
            CROSS JOIN LATERAL (SELECT count(*)::int AS total_piaps FROM piap WHERE reuniao_id = r.id) pp
            CROSS JOIN LATERAL (
                SELECT count(*)::int AS total_planos_abertos FROM plano_acao
                WHERE reuniao_id = r.id AND concluido IS NOT TRUE
                  AND upper(coalesce(status, '')) NOT IN ('CONCLUIDO', 'CANCELADO')) pl
            ORDER BY r.id {direcao}
            """;

        var parametros = new { filtro.PlantaId, filtro.Nivel, Quantidade = pagina.Limit + 1, pagina.Offset };
        return executor.ExecutarAsync<IReadOnlyList<ReuniaoLinha>>(sql, parametros,
            async r => (await r.ReadAsync<ReuniaoLinha>()).AsList(), ct);
    }

    public Task<ResumoDados?> ObterResumoAsync(long id, CancellationToken ct) =>
        executor.ExecutarAsync(ResumoConsulta.Texto, new { Id = id }, ResumoConsulta.Ler, ct);

    private static string? CondicaoDoTurno(string? turno) => turno?.Trim().ToUpperInvariant() switch
    {
        "A" or "MANHA" => "EXTRACT(HOUR FROM inicio) >= 6 AND EXTRACT(HOUR FROM inicio) < 14",
        "B" or "TARDE" => "EXTRACT(HOUR FROM inicio) >= 14 AND EXTRACT(HOUR FROM inicio) < 22",
        "C" or "NOITE" => "(EXTRACT(HOUR FROM inicio) >= 22 OR EXTRACT(HOUR FROM inicio) < 6)",
        _ => null
    };
}
