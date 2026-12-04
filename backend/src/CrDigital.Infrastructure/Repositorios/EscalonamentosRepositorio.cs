using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class EscalonamentosRepositorio(ExecutorSql executor) : IEscalonamentosRepositorio
{
    public Task<EscalonamentosDados> ListarAsync(FiltroEscalonamentos filtro, Pagina pagina, CancellationToken ct)
    {
        var condicoes = new List<string>();
        if (filtro.NivelOrigem is not null) condicoes.Add("nivel_origem = @NivelOrigem");
        if (filtro.NivelDestino is not null) condicoes.Add("nivel_destino = @NivelDestino");
        var direcao = Sql.Direcao(pagina.Descendente);

        var recorte = $"""
            SELECT * FROM escalonamento {Sql.Onde(condicoes)}
            ORDER BY id {direcao} LIMIT @Quantidade OFFSET @Offset
            """;

        // A lista de ids visitados interrompe a recursão caso os vínculos formem um ciclo.
        var sql = $"""
            WITH pagina AS ({recorte})
            SELECT {Sql.ColunasEscalonamento("e")},
                   p.problema AS piap_problema, p.status AS piap_status,
                   CASE WHEN p.id IS NULL THEN NULL ELSE coalesce(p.planta_id, 0) END AS piap_planta_id
            FROM pagina e LEFT JOIN piap p ON p.id = e.piap_id
            ORDER BY e.id {direcao};

            WITH RECURSIVE pagina AS ({recorte}),
            cadeia AS (
                SELECT p.id AS raiz, a.id, a.nivel_origem, a.nivel_destino, a.campo_escalonado_id,
                       1 AS profundidade, ARRAY[p.id, a.id] AS visitados
                FROM pagina p JOIN escalonamento a ON a.id = p.campo_escalonado_id AND a.id <> p.id
                UNION ALL
                SELECT c.raiz, a.id, a.nivel_origem, a.nivel_destino, a.campo_escalonado_id,
                       c.profundidade + 1, c.visitados || a.id
                FROM cadeia c JOIN escalonamento a ON a.id = c.campo_escalonado_id
                WHERE a.id <> ALL (c.visitados)
            )
            SELECT raiz, id, coalesce(nivel_origem, '') AS nivel_origem,
                   coalesce(nivel_destino, '') AS nivel_destino, profundidade
            FROM cadeia ORDER BY raiz, profundidade;
            """;

        var parametros = new { filtro.NivelOrigem, filtro.NivelDestino, Quantidade = pagina.Limit + 1, pagina.Offset };
        return executor.ExecutarAsync(sql, parametros, async r => new EscalonamentosDados(
            (await r.ReadAsync<EscalonamentoLinha>()).AsList(),
            (await r.ReadAsync<EloLinha>()).AsList()), ct);
    }
}
