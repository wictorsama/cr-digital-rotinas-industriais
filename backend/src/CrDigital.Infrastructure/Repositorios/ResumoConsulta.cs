using CrDigital.Core.Dados;
using Dapper;

namespace CrDigital.Infrastructure.Repositorios;

/// <summary>Nove conjuntos de resultados lidos em uma única ida ao banco.</summary>
internal static class ResumoConsulta
{
    public static readonly string Texto = $"""
        SELECT {Sql.ColunasReuniao("r")}, p.nome AS planta_nome, p.codigo AS planta_codigo
        FROM reuniao r LEFT JOIN planta p ON p.id = r.planta_id
        WHERE r.id = @Id;

        SELECT u.pessoa_id, p.nome, p.email, p.cargo, coalesce(u.presente, false) AS presente, u.papel
        FROM reuniao_usuario u LEFT JOIN pessoa p ON p.id = u.pessoa_id
        WHERE u.reuniao_id = @Id ORDER BY u.pessoa_id;

        SELECT rp.pilar_id, p.descricao, coalesce(p.ordem, 0)::int AS ordem,
               coalesce(rp.timer_segundos, 0) AS timer_segundos, coalesce(rp.observacao, '') AS observacao
        FROM reuniao_pilar rp LEFT JOIN pilar p ON p.id = rp.pilar_id
        WHERE rp.reuniao_id = @Id ORDER BY p.ordem, rp.pilar_id;

        SELECT v.id, v.indicador_id, i.nome, i.unidade, coalesce(i.meta, 0) AS indicador_meta,
               coalesce(i.limite_verde, 0) AS limite_verde, coalesce(i.limite_amarelo, 0) AS limite_amarelo,
               {Sql.Data("v.periodo")} AS periodo, coalesce(v.real, 0) AS real, coalesce(v.acumulado, 0) AS acumulado,
               v.override_valor, coalesce(v.origem, 'SISTEMA') AS origem, m.valor AS meta_valor
        FROM indicador_valor v
        JOIN reuniao r ON r.id = v.reuniao_id
        LEFT JOIN indicador i ON i.id = v.indicador_id
        LEFT JOIN LATERAL (
            SELECT valor FROM meta_indicador
            WHERE planta_id = r.planta_id AND indicador_id = v.indicador_id AND periodo = v.periodo
            ORDER BY id DESC LIMIT 1) m ON true
        WHERE v.reuniao_id = @Id ORDER BY v.id;

        SELECT a.id, a.dono_id, p.nome AS dono_nome, p.cargo AS dono_cargo, coalesce(a.descricao, '') AS descricao,
               {Sql.Data("a.prazo")} AS prazo, coalesce(a.status, '') AS status, coalesce(a.semaforo, '') AS semaforo,
               coalesce(a.concluido, false) AS concluido
        FROM plano_acao a LEFT JOIN pessoa p ON p.id = a.dono_id
        WHERE a.reuniao_id = @Id ORDER BY a.id;

        SELECT c.id, c.entidade_id, coalesce(c.texto, '') AS texto, {Sql.DataHora("c.criado_em")} AS criado_em
        FROM plano_acao a JOIN comentario c ON c.entidade_tipo = 'PLANO' AND c.entidade_id = a.id
        WHERE a.reuniao_id = @Id ORDER BY c.id;

        SELECT {Sql.ColunasPiap("p")}, a.nome AS autor_nome, a.cargo AS autor_cargo
        FROM piap p LEFT JOIN pessoa a ON a.id = p.criado_por
        WHERE p.reuniao_id = @Id ORDER BY p.id;

        SELECT {Sql.ColunasEscalonamento("e")}
        FROM piap p JOIN escalonamento e ON e.piap_id = p.id
        WHERE p.reuniao_id = @Id ORDER BY e.id;

        SELECT c.id, c.entidade_id, a.nome AS autor, coalesce(c.texto, '') AS texto,
               {Sql.DataHora("c.criado_em")} AS criado_em
        FROM comentario c LEFT JOIN pessoa a ON a.id = c.pessoa_id
        WHERE c.entidade_tipo = 'REUNIAO' AND c.entidade_id = @Id ORDER BY c.id;
        """;

    public static async Task<ResumoDados?> Ler(SqlMapper.GridReader r)
    {
        var reuniao = await r.ReadSingleOrDefaultAsync<ReuniaoDados>();
        if (reuniao is null) return null;

        return new ResumoDados(reuniao,
            (await r.ReadAsync<ParticipanteLinha>()).AsList(),
            (await r.ReadAsync<PilarLinha>()).AsList(),
            (await r.ReadAsync<IndicadorReuniaoLinha>()).AsList(),
            (await r.ReadAsync<PlanoLinha>()).AsList(),
            (await r.ReadAsync<ComentarioLinha>()).AsList(),
            (await r.ReadAsync<PiapDados>()).AsList(),
            (await r.ReadAsync<EscalonamentoDados>()).AsList(),
            (await r.ReadAsync<ComentarioLinha>()).AsList());
    }
}
