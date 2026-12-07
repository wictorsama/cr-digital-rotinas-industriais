using System.Diagnostics;
using CrDigital.Core.Contratos;
using CrDigital.Core.Dados;
using CrDigital.Core.Montagem;
using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure;

namespace CrDigital.Api.Endpoints;

public static class Reunioes
{
    private const int LimitePadrao = 12;

    public static void MapReunioes(this IEndpointRouteBuilder rotas)
    {
        rotas.MapGet("/api/plantas", async (IPlantasRepositorio repositorio, CancellationToken ct) =>
            Results.Json(await repositorio.ListarAsync(ct)))
            .Descrever<IReadOnlyList<Planta>>("Plantas cadastradas");

        rotas.MapGet("/api/reunioes", async (
            string? plantaId, string? nivel, string? turno, string? limit, string? offset, string? ordem,
            IReunioesRepositorio repositorio, ExecutorSql executor, CancellationToken ct) =>
        {
            var relogio = Stopwatch.StartNew();
            var filtro = new FiltroReunioes(
                Parametros.PlantaIdOpcional(plantaId), Parametros.Nivel(nivel, "nivel inválido"), turno);
            var pagina = Parametros.LerPagina(limit, offset, ordem, LimitePadrao);

            var linhas = await repositorio.ListarAsync(filtro, pagina, ct);
            var itens = linhas.Select(MontagemReunioes.Item).ToList();
            return Results.Json(Paginador.Montar(itens, pagina, relogio.ElapsedMilliseconds, executor.Comandos));
        }).Descrever<ListaPaginada<ReuniaoItem>>("Reuniões com presença, PIAPS e planos em aberto", 400);

        rotas.MapGet("/api/reunioes/{id}/resumo", async (
            string id, IReunioesRepositorio repositorio, ExecutorSql executor, CancellationToken ct) =>
        {
            var relogio = Stopwatch.StartNew();
            var dados = await repositorio.ObterResumoAsync(Parametros.ReuniaoId(id), ct);
            return dados is null
                ? Results.Json(new ErroResposta("Reunião não encontrada"), statusCode: 404)
                : Results.Json(MontagemResumo.Montar(dados, relogio.ElapsedMilliseconds, executor.Comandos));
        }).Descrever<ResumoResposta>("Síntese completa de uma reunião", 400, 404);
    }
}
