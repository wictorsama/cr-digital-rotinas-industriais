using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Repositorios;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

public sealed class PiapsRepositorio(ExecutorSql executor) : IPiapsRepositorio
{
    private const int ComentariosPorPiap = 5;

    public Task<PiapsDados> ListarAsync(FiltroPiaps filtro, Pagina pagina, CancellationToken ct)
    {
        var condicoes = new List<string>();
        if (filtro.Status is not null) condicoes.Add("upper(status) = @Status");
        if (filtro.Top3 is { } top3) condicoes.Add(top3 ? "top3 = TRUE" : "top3 = FALSE");
        var direcao = Sql.Direcao(pagina.Descendente);

        var recorte = $"""
            SELECT * FROM piap {Sql.Onde(condicoes)}
            ORDER BY id {direcao} LIMIT @Quantidade OFFSET @Offset
            """;

        var sql = $"""
            WITH pagina AS ({recorte})
            SELECT {Sql.ColunasPiap("p")}, coalesce(p.planta_id, 0) AS planta_id, coalesce(p.reuniao_id, 0) AS reuniao_id,
                   a.nome AS autor_nome, a.cargo AS autor_cargo
            FROM pagina p LEFT JOIN pessoa a ON a.id = p.criado_por
            ORDER BY p.id {direcao};

            WITH pagina AS ({recorte})
            SELECT {Sql.ColunasEscalonamento("e")}
            FROM pagina p JOIN escalonamento e ON e.piap_id = p.id
            ORDER BY e.piap_id, e.id;

            WITH pagina AS ({recorte})
            SELECT c.id, p.id AS entidade_id, a.nome AS autor, c.texto, c.criado_em
            FROM pagina p
            CROSS JOIN LATERAL (
                SELECT id, pessoa_id, coalesce(texto, '') AS texto, {Sql.DataHora("criado_em")} AS criado_em,
                       criado_em AS ordem
                FROM comentario
                WHERE entidade_tipo = 'PIAP' AND entidade_id = p.id
                ORDER BY comentario.criado_em DESC, id DESC
                LIMIT {ComentariosPorPiap}) c
            LEFT JOIN pessoa a ON a.id = c.pessoa_id
            ORDER BY p.id, c.ordem DESC, c.id DESC;
            """;

        var parametros = new { filtro.Status, Quantidade = pagina.Limit + 1, pagina.Offset };
        return executor.ExecutarAsync(sql, parametros, async r => new PiapsDados(
            (await r.ReadAsync<PiapLinha>()).AsList(),
            (await r.ReadAsync<EscalonamentoDados>()).AsList(),
            (await r.ReadAsync<ComentarioLinha>()).AsList()), ct);
    }
}
