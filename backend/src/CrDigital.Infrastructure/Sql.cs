namespace CrDigital.Infrastructure;

internal static class Sql
{
    // Datas saem do banco já no formato do contrato.
    public static string Data(string coluna) => $"coalesce(to_char({coluna}, 'YYYY-MM-DD'), '')";
    public static string DataHora(string coluna) => $"coalesce(to_char({coluna}, 'YYYY-MM-DD HH24:MI:SS'), '')";

    public static string Onde(IReadOnlyCollection<string> condicoes) =>
        condicoes.Count == 0 ? "" : "WHERE " + string.Join(" AND ", condicoes);

    // Só recebe valores fixos do código; nunca texto vindo da requisição.
    public static string Direcao(bool descendente) => descendente ? "DESC" : "ASC";

    public static string ColunasReuniao(string a) => $"""
        {a}.id, coalesce({a}.planta_id, 0) AS planta_id, coalesce({a}.nivel, 'N1') AS nivel,
        {Data(a + ".data_reuniao")} AS data_reuniao, coalesce({a}.dia_semana, '') AS dia_semana,
        {DataHora(a + ".inicio")} AS inicio, {DataHora(a + ".fim")} AS fim,
        coalesce({a}.status, 'ABERTA') AS status, coalesce({a}.campo_timer_segundos, 0) AS campo_timer_segundos,
        coalesce({a}.resumo_texto, '') AS resumo_texto
        """;

    public static string ColunasPiap(string a) => $"""
        {a}.id, {a}.criado_por, coalesce({a}.problema, '') AS problema, coalesce({a}.impacto, '') AS impacto,
        coalesce({a}.acao_imediata, '') AS acao_imediata, coalesce({a}.top3, false) AS top3,
        coalesce({a}.go_and_see, false) AS go_and_see, coalesce({a}.suporte_solicitado, false) AS suporte_solicitado,
        coalesce({a}.status, '') AS status, {DataHora(a + ".criado_em")} AS criado_em
        """;

    public static string ColunasEscalonamento(string a) => $"""
        {a}.id, {a}.piap_id, coalesce({a}.nivel_origem, '') AS nivel_origem,
        coalesce({a}.nivel_destino, '') AS nivel_destino, {a}.campo_escalonado_id,
        coalesce({a}.motivo, '') AS motivo, {DataHora(a + ".criado_em")} AS criado_em
        """;
}
