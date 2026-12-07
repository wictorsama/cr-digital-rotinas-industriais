using System.Diagnostics;
using CrDigital.Core.Contratos;
using CrDigital.Core.Montagem;
using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure;

namespace CrDigital.Api.Endpoints;

public static class Piaps
{
    private const int LimitePadrao = 12;

    public static void MapPiaps(this IEndpointRouteBuilder rotas) =>
        rotas.MapGet("/api/piaps", async (
            string? status, string? top3, string? limit, string? offset, string? ordem,
            IPiapsRepositorio repositorio, ExecutorSql executor, CancellationToken ct) =>
        {
            var relogio = Stopwatch.StartNew();
            var filtro = new FiltroPiaps(Parametros.Status(status), Parametros.Top3(top3));
            var pagina = Parametros.LerPagina(limit, offset, ordem, LimitePadrao);

            var dados = await repositorio.ListarAsync(filtro, pagina, ct);
            return Results.Json(Paginador.Montar(MontagemPiaps.Itens(dados), pagina, relogio.ElapsedMilliseconds, executor.Comandos));
        }).Descrever<ListaPaginada<PiapItem>>("PIAPS com autor, escalonamentos e comentários", 400);
}
