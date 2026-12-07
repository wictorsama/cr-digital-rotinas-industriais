using System.Diagnostics;
using CrDigital.Core.Contratos;
using CrDigital.Core.Montagem;
using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure;

namespace CrDigital.Api.Endpoints;

public static class Escalonamentos
{
    private const int LimitePadrao = 15;

    public static void MapEscalonamentos(this IEndpointRouteBuilder rotas) =>
        rotas.MapGet("/api/escalonamentos", async (
            string? nivelOrigem, string? nivelDestino, string? limit, string? offset, string? ordem,
            IEscalonamentosRepositorio repositorio, ExecutorSql executor, CancellationToken ct) =>
        {
            var relogio = Stopwatch.StartNew();
            var filtro = new FiltroEscalonamentos(
                Parametros.Nivel(nivelOrigem, "nivelOrigem inválido", listarAceitos: false),
                Parametros.Nivel(nivelDestino, "nivelDestino inválido", listarAceitos: false));
            var pagina = Parametros.LerPagina(limit, offset, ordem, LimitePadrao);

            var dados = await repositorio.ListarAsync(filtro, pagina, ct);
            return Results.Json(Paginador.Montar(
                MontagemEscalonamentos.Itens(dados), pagina, relogio.ElapsedMilliseconds, executor.Comandos));
        }).Descrever<ListaPaginada<EscalonamentoItem>>("Escalonamentos com a cadeia anterior", 400);
}
