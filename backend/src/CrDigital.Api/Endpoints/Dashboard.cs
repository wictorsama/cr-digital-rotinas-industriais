using System.Diagnostics;
using System.Globalization;
using CrDigital.Core.Contratos;
using CrDigital.Core.Montagem;
using CrDigital.Core.Repositorios;
using CrDigital.Infrastructure;

namespace CrDigital.Api.Endpoints;

public static class Dashboard
{
    private const int SnapshotsPadrao = 10;
    private const int SnapshotsMaximo = 30;

    public static void MapDashboard(this IEndpointRouteBuilder rotas) =>
        rotas.MapGet("/api/dashboard/{plantaId}", async (
            string plantaId, string? dias, IDashboardRepositorio repositorio, ExecutorSql executor, CancellationToken ct) =>
        {
            var relogio = Stopwatch.StartNew();
            var id = Parametros.PlantaId(plantaId, "ID de planta inválido");

            var dados = await repositorio.ObterAsync(id, Janela(dias), ct);
            return dados is null
                ? Results.Json(new ErroResposta("Planta não encontrada"), statusCode: 404)
                : Results.Json(MontagemDashboard.Montar(dados, relogio.ElapsedMilliseconds, executor.Comandos));
        }).Descrever<DashboardResposta>("Indicadores, snapshots e saúde operacional de uma planta", 400, 404);

    // Valores fora de 1 a 30 são ignorados, como no contrato original.
    private static int Janela(string? dias) =>
        int.TryParse(dias, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n is >= 1 and <= SnapshotsMaximo
            ? n
            : SnapshotsPadrao;
}
