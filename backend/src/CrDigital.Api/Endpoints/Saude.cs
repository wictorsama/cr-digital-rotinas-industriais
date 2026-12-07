using CrDigital.Core.Contratos;
using CrDigital.Core.Repositorios;

namespace CrDigital.Api.Endpoints;

public static class Saude
{
    private const string Servico = "cr-digital-api";

    public static void MapSaude(this IEndpointRouteBuilder rotas) =>
        rotas.MapGet("/health", async (ISaudeRepositorio repositorio, ILoggerFactory logs, CancellationToken ct) =>
        {
            try
            {
                await repositorio.VerificarAsync(ct);
                return Results.Json(new SaudeResposta("ok", Servico, "postgres"));
            }
            catch (Exception falha) when (falha is not OperationCanceledException)
            {
                logs.CreateLogger("Saude").LogError(falha, "Banco indisponível");
                return Results.Json(new SaudeResposta("erro", Servico, "offline"), statusCode: 503);
            }
        }).WithSummary("Estado do serviço e da conexão com o banco")
            .Produces<SaudeResposta>().Produces<SaudeResposta>(503);
}
